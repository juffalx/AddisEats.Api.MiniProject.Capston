namespace AddisEats.Api.MiniProject.Capston.Hubs;

public static class HubNames
{
    public const string Watch = "Watch";
    public const string OrderStatusChanged = "OrderStatusChanged";

    public static string OrderGroup(int orderId) => $"order-{orderId}";
}