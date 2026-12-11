namespace AddisEats.Api.MiniProject.Capston.Notifications;

public record ComplaintRaised(
    int ComplaintId,
    string? CorrelationId);