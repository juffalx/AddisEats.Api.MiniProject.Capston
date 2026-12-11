using AddisEats.Api.MiniProject.Capston.Ai;
using AddisEats.Api.MiniProject.Capston.Services.ComplaintService;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public class ComplaintRaisedHandler : IEventHandler<ComplaintRaised>
{
    private readonly IComplaintService _complaints;
    private readonly IOrderService _orders;
    private readonly IAiClient _ai;
    private readonly ILogger<ComplaintRaisedHandler> _logger;

    public ComplaintRaisedHandler(
        IComplaintService complaints, IOrderService orders, IAiClient ai,
        ILogger<ComplaintRaisedHandler> logger)
    {
        _complaints = complaints;
        _orders = orders;
        _ai = ai;
        _logger = logger;
    }

    public async Task HandleAsync(ComplaintRaised e, CancellationToken ct)
    {
        using var scope = _logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = e.CorrelationId ?? "none",
            ["ComplaintId"] = e.ComplaintId
        });

        var found = _complaints.GetById(e.ComplaintId);
        if (!found.IsSuccess) return;

        var complaint = found.Value!;

        var order = _orders.GetByID(complaint.OrderId);
        var clean = PiiScrubber.Scrub(complaint.Text, new[] { order?.CustomerPhone });

        _logger.LogInformation(
            "Complaint text length before scrub {Before}, after scrub {After}",
            complaint.Text.Length, clean.Length);

        var result = await _ai.ClassifyComplaintAsync(clean, ct);
        if (!result.IsSuccess)
        {
            _logger.LogWarning("AI classification failed with {ErrorCode}; complaint stays in {Queue}",
                result.Error!.Code, complaint.Queue);
            return;
        }

        // The model suggested; plain code decides. Instruction-like text goes to a human.
        var suspicious = InjectionHeuristics.LooksLikeInjection(complaint.Text);
        var queue = QueueRouter.Route(result.Value!, suspicious);

        _complaints.ApplyClassification(
            complaint.Id, result.Value!.Category.ToString(), result.Value.Confidence, queue, needsReview: suspicious);

        _logger.LogInformation(
            "Complaint classified as {Category} ({Confidence}), routed to {Queue}, suspicious={Suspicious}",
            result.Value.Category, result.Value.Confidence, queue, suspicious);
    }
}