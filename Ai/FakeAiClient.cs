using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Ai;

public class FakeAiClient : IAiClient
{
    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct) =>
        Task.FromResult(Result<Classification>.Success(new Classification(ComplaintCategory.Other, 0d)));
}