namespace AddisEats.Api.MiniProject.Capston.Notifications;

public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody,
    string? IdempotencyKey = null);