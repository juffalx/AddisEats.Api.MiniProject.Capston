using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using AddisEats.Api.MiniProject.Capston.Results;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.MiniProject.Capston.Ai;

public class HostedAiClient : IAiClient
{
    private const int MaxAttempts = 3;   // 3 x 10s = 30s and 3x the cost, at most
    private static readonly TimeSpan MaxRetryAfter = TimeSpan.FromSeconds(5);

    private readonly HttpClient _http;
    private readonly AiOptions _options;
    private readonly ILogger<HostedAiClient> _logger;

    public HostedAiClient(HttpClient http, IOptions<AiOptions> options, ILogger<HostedAiClient> logger)
    {
        _http = http;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        var request = new
        {
            model = _options.Model,
            temperature = 0,                   // same answer for the same input
            max_tokens = _options.MaxTokens,   // a budget, not a guess
            messages = new object[]
            {
                new { role = "system", content = ComplaintPrompt.System },
                new { role = "user",   content = ComplaintPrompt.Wrap(text) }
            }
        };

        var timeoutRetried = false;
        Result<Classification>? lastFailure = null;

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                _logger.LogInformation("AI call attempt {Attempt} of {Max}", attempt, MaxAttempts);

                using var res = await _http.PostAsJsonAsync("/v1/chat", request, ct);

                if (res.IsSuccessStatusCode)
                    return ReadCompletion(await res.Content.ReadAsStringAsync(ct));

                var status = (int)res.StatusCode;
                lastFailure = FailureFor(res.StatusCode);

                // Retry only the transient: 429 and 5xx. 400 and 401 fail identically every time.
                var transient = res.StatusCode == HttpStatusCode.TooManyRequests || status >= 500;
                if (!transient || attempt == MaxAttempts)
                {
                    _logger.LogWarning("AI provider returned {Status}", status);
                    return lastFailure;
                }

                await Task.Delay(DelayFor(res, attempt), ct);
            }
            catch (TaskCanceledException) when (!ct.IsCancellationRequested)
            {
                // HttpClient.Timeout fired. The provider may still have finished and billed us,
                // so a timeout is retried once at most.
                lastFailure = AiErrors.Fail(AiErrors.Timeout, "The AI provider did not answer in time.");

                if (timeoutRetried || attempt == MaxAttempts)
                    return lastFailure;

                timeoutRetried = true;
            }
            catch (HttpRequestException ex)
            {
                lastFailure = AiErrors.Fail(AiErrors.Unavailable, "The AI provider could not be reached.");

                if (attempt == MaxAttempts)
                {
                    _logger.LogWarning(ex, "AI provider unreachable");
                    return lastFailure;
                }

                await Task.Delay(TimeSpan.FromMilliseconds(500 * attempt), ct);
            }
        }

        return lastFailure ?? AiErrors.Fail(AiErrors.Unavailable, "The AI provider could not be reached.");
    }

    // ADAPT to the sanSdbox reply shape. Assumes:
    // { "choices":[{"message":{"content":"..."}}], "usage":{"prompt_tokens":n,"completion_tokens":n} }
    private Result<Classification> ReadCompletion(string body)
    {
        string? content;
        try
        {
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            content = root.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();

            if (root.TryGetProperty("usage", out var usage))
            {
                _logger.LogInformation(
                    "AI tokens prompt={PromptTokens} completion={CompletionTokens}",
                    usage.TryGetProperty("prompt_tokens", out var p) ? p.GetInt32() : -1,
                    usage.TryGetProperty("completion_tokens", out var c) ? c.GetInt32() : -1);
            }
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException
                                       or InvalidOperationException or IndexOutOfRangeException
                                       or FormatException)
        {
            return AiErrors.Fail(AiErrors.Unparseable, "Could not read the response.");
        }

        // Never log the prompt or the reply: both contain the customer's text.
        return AiResponseParser.Parse(content);
    }

    private static Result<Classification> FailureFor(HttpStatusCode status) => status switch
    {
        HttpStatusCode.TooManyRequests =>
            AiErrors.Fail(AiErrors.RateLimited, "The AI provider is rate limiting us."),
        HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
            AiErrors.Fail(AiErrors.AuthFailed, "The AI provider rejected our credentials."),
        HttpStatusCode.BadRequest =>
            AiErrors.Fail(AiErrors.BadRequest, "The AI provider rejected the request."),
        _ => AiErrors.Fail(AiErrors.Unavailable, "The AI provider is unavailable.")
    };

    private static TimeSpan DelayFor(HttpResponseMessage res, int attempt)
    {
        if (res.Headers.RetryAfter?.Delta is { } d)
            return d > MaxRetryAfter ? MaxRetryAfter : d;

        return TimeSpan.FromMilliseconds(500 * Math.Pow(2, attempt - 1));   // 0.5s, 1s, 2s
    }
}s