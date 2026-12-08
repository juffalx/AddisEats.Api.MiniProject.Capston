using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public interface IEmailSender
{
    Task<Result<string>> SendAsync(EmailMessage message, CancellationToken ct);
}