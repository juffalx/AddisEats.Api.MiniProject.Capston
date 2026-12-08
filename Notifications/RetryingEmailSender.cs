using System.Collections.Concurrent;
using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public class RetryingEmailSender : IEmailSender
{
    private const int MaxAttempts = 5;
    private static readonly ConcurrentDictionary<string, string> Sent = new();

    private readonly IEmailSender _inner;
    private readonly ILogger<RetryingEmailSender> _logger;

    public RetryingEmailSender(IEmailSender inner, ILogger<RetryingEmailSender> logger)
    {
        _inner = inner;
        _logger = logger;
    }

    public async Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct)
    {
        var key = message.IdempotencyKey;

        if (key is not null && Sent.TryGetValue(key, out var existingId))
        {
            return Result<string>.Success(existingId);
        }

        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            try
            {
                var result = await _inner.SendAsync(message, ct);

                if (result.IsSuccess && key is not null)
                {
                    Sent[key] = result.Value!;
                }

                return result;
            }
            catch (Exception ex) when (ex is TimeoutException or HttpRequestException)
            {
                _logger.LogWarning(
                    "Email attempt {Attempt} of {MaxAttempts} failed with {Reason}",
                    attempt,
                    MaxAttempts,
                    ex.GetType().Name);

                if (attempt == MaxAttempts)
                {
                    break;
                }

                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)), ct);
            }
        }

        DeadLetters.Items.Enqueue(new DeadLetter(
            key ?? "no-key",
            DateTime.UtcNow,
            MaxAttempts,
            "Timeout or network failure"));

        return Result<string>.Failure(new Error
        {
            Code = "Email_Send_Failed",
            Message = "Email could not be sent after retries."
        });
    }
}