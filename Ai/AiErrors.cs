using AddisEats.Api.MiniProject.Capston.Results;

namespace AddisEats.Api.MiniProject.Capston.Ai;

public static class AiErrors
{
    public const string Unparseable = "AI_UNPARSEABLE";     // 502
    public const string Timeout = "AI_TIMEOUT";             // 504
    public const string Unavailable = "AI_UNAVAILABLE";     // 502
    public const string RateLimited = "AI_RATE_LIMITED";    // 503
    public const string AuthFailed = "AI_AUTH_FAILED";      // 500
    public const string BadRequest = "AI_BAD_REQUEST";      // 502

    public static Result<Classification> Fail(string code, string message) =>
        Result<Classification>.Failure(new Error { Code = code, Message = message });
}