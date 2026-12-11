using AddisEats.Api.MiniProject.Capston.Models;

namespace AddisEats.Api.MiniProject.Capston.DTOs;

public record ComplaintDto(
    int Id,
    int OrderId,
    string Text,
    DateTime CreatedUtc,
    string? Category,
    double? Confidence,
    string Queue,
    bool NeedsReview)
{
    public static ComplaintDto From(Complaint c) => new(
        c.Id,
        c.OrderId,
        c.Text,
        c.CreatedUtc,
        c.Category,
        c.Confidence,
        c.Queue,
        c.NeedsReview);
}