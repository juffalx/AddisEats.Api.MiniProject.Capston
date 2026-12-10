
using AddisEats.Api.MiniProject.Capston.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

[Authorize]
public class OrderHub : Hub
{
    private readonly ILogger<OrderHub> _logger;

    public OrderHub(ILogger<OrderHub> logger)
    {
        _logger = logger;
    }
    // add on purpose for insecure 
    public async Task Watch(int orderId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, HubNames.OrderGroup(orderId));
    }
    public override async Task OnConnectedAsync()
    {
        _logger.LogInformation("Hub Connected {ConnectedId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        _logger.LogInformation("Hub disconnected {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}