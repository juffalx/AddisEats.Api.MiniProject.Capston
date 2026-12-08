using System.Collections.Concurrent;
using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public class FlakyEmailSender : IEmailSender
{
    private static readonly ConcurrentDictionary<string, int> Attempts = new();

    private readonly IEmailSender _inner;
    private readonly int _failures;

    public FlakyEmailSender(IEmailSender inner, int failures)
    {
        _inner = inner;
        _failures = failures;
    }

    public Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct)
    {
        var key = message.IdempotencyKey ?? $"{message.To}|{message.Subject}";
        var count = Attempts.AddOrUpdate(key, 1, (_, current) => current + 1);

        if (count <= _failures)
        {
            throw new TimeoutException("Simulated provider timeout.");
        }

        return _inner.SendAsync(message, ct);
    }
}