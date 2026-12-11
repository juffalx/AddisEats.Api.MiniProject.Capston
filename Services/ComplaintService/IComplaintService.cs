using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Services.ComplaintService;

public interface IComplaintService
{
    Result<Complaint> Add(int orderId, string text);
    Result<Complaint> GetById(int id);
    void ApplyClassification(int id, string category, double confidence, string queue, bool needsReview);
}