namespace AddisEats.Api.MiniProject.Capston.Models;

public class Complaint
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; }
    public string? Category { get; set; }
    public double? Confidence { get; set; }
    public string Queue { get; set; } = "General";
    public bool NeedsReview { get; set; }
}