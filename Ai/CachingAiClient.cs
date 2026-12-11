using System.Security.Cryptography;
using System.Text;
using AddisEats.Api.MiniProject.Capston.Results;
using Microsoft.Extensions.Caching.Memory;

namespace AddisEats.Api.MiniProject.Capston.Ai;


public class CachingAiClient : IAiClient
{
    private static readonly TimeSpan Ttl = TimeSpan.FromHours(24);

    private readonly HostedAiClient _inner;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachingAiClient> _logger;

    public CachingAiClient(HostedAiClient inner, IMemoryCache cache, ILogger<CachingAiClient> logger)
    {
        _inner = inner;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        var key = "ai:complaint:" + Sha256(text.Trim());

        if (_cache.TryGetValue(key, out Classification? hit) && hit is not null)
        {
            _logger.LogInformation("AI cache hit, no provider call made");
            return Result<Classification>.Success(hit);
        }

        var result = await _inner.ClassifyComplaintAsync(text, ct);

        if (result.IsSuccess)
            _cache.Set(key, result.Value!, Ttl);

        return result;
    }

    private static string Sha256(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}