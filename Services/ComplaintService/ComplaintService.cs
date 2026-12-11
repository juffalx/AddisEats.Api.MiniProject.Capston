using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Notifications;
using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Services.ComplaintService;

public class ComplaintService : IComplaintService
{
    private static readonly List<Complaint> _complaints = new();
    private static readonly object _lock = new();
    private static int _nextId = 1;

    private readonly IEventBus _events;
    private readonly IHttpContextAccessor _http;
    private readonly ILogger<ComplaintService> _logger;

    public ComplaintService(IEventBus events, IHttpContextAccessor http, ILogger<ComplaintService> logger)
    {
        _events = events;
        _http = http;
        _logger = logger;
    }

    public Result<Complaint> Add(int orderId, string text)
    {
        Complaint complaint;

        // STORE FIRST. The model is contacted afterwards, so the feature can fail
        // completely without the customer losing what they wrote.
        lock (_lock)
        {
            complaint = new Complaint
            {
                Id = _nextId++,
                OrderId = orderId,
                Text = text,
                CreatedUtc = DateTime.UtcNow
            };
            _complaints.Add(complaint);
        }

        _logger.LogInformation("Complaint {ComplaintId} stored for order {OrderId}", complaint.Id, orderId);

        // Nothing waits for the model.
        _events.Raise(new ComplaintRaised(complaint.Id, _http.HttpContext?.TraceIdentifier));

        return Result<Complaint>.Success(complaint);
    }

    public Result<Complaint> GetById(int id)
    {
        lock (_lock)
        {
            var found = _complaints.FirstOrDefault(c => c.Id == id);

            return found is null
                ? Result<Complaint>.Failure(new Error
                {
                    Code = "COMPLAINT_NOT_FOUND",
                    Message = "Complaint was not found."
                })
                : Result<Complaint>.Success(found);
        }
    }

    public void ApplyClassification(int id, string category, double confidence, string queue, bool needsReview)
    {
        lock (_lock)
        {
            var found = _complaints.FirstOrDefault(c => c.Id == id);
            if (found is null) return;

            found.Category = category;
            found.Confidence = confidence;
            found.Queue = queue;
            found.NeedsReview = needsReview;
        }
    }
}