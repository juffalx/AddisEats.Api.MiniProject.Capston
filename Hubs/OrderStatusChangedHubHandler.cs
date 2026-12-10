using AddisEats.Api.MiniProject.Capston.Notifications;
using Microsoft.AspNetCore.SignalR;

namespace AddisEats.Api.MiniProject.Capston.Hubs;

public record OrderStatusDto(int OrderId, string Status);

public class OrderStatusChangedHubHandler : IEventHandler<OrderStatusChanged>
{
    private readonly IHubContext<OrderHub> _hub;
    private readonly ILogger<OrderStatusChangedHubHandler> _logger;

    public OrderStatusChangedHubHandler(
        IHubContext<OrderHub> hub,
        ILogger<OrderStatusChangedHubHandler> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public async Task HandleAsync(OrderStatusChanged e, CancellationToken ct)
    {
        var dto = new OrderStatusDto(e.OrderId, e.Status.ToString());

        await _hub.Clients
            .Group(HubNames.OrderGroup(e.OrderId))
            .SendAsync(HubNames.OrderStatusChanged, dto, ct);

        _logger.LogInformation("Pushed status change for order {OrderId}", e.OrderId);
    }
}