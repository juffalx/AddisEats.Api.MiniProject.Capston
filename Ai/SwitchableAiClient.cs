using AddisEats.Api.MiniProject.Capston.Results;
using Microsoft.Extensions.Options;

namespace AddisEats.Api.MiniProject.Capston.Ai;


public class SwitchableAiClient : IAiClient
{
    private readonly IOptionsMonitor<AiOptions> _options;
    private readonly IServiceProvider _services;

    public SwitchableAiClient(IOptionsMonitor<AiOptions> options, IServiceProvider services)
    {
        _options = options;
        _services = services;
    }

    public Task<Result<Classification>> ClassifyComplaintAsync(string text, CancellationToken ct)
    {
        IAiClient target = _options.CurrentValue.Enabled
            ? _services.GetRequiredService<CachingAiClient>()
            : _services.GetRequiredService<FakeAiClient>();

        return target.ClassifyComplaintAsync(text, ct);
    }
}