namespace AddisEats.Api.MiniProject.Capston.Notifications;

public record OrderPlaced(int OrderId);

public interface IEventHandler<in TEvent>
{
    Task HandleAsync(TEvent e, CancellationToken ct);
}

public interface IEventBus
{
    void Raise<TEvent>(TEvent e);
}

public class InProcessEventBus : IEventBus
{
    private readonly IServiceScopeFactory _scopes;
    private readonly ILogger<InProcessEventBus> _logger;

    public InProcessEventBus(IServiceScopeFactory scopes, ILogger<InProcessEventBus> logger)
    {
        _scopes = scopes;
        _logger = logger;
    }

    public void Raise<TEvent>(TEvent e)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = _scopes.CreateScope();
                foreach (var handler in scope.ServiceProvider.GetServices<IEventHandler<TEvent>>())
                {
                    await handler.HandleAsync(e, CancellationToken.None);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Handling event {EventName} failed", typeof(TEvent).Name);
            }
        });
    }
}   