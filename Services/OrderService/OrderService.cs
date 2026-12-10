
using AddisEats.Api.MiniProject.Capston.DTOs;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Models;
using AddisEats.Api.MiniProject.Capston.Results;
using System.Linq;
using AddisEats.Api.MiniProject.Capston.Notifications;

namespace AddisEats.Api.MiniProject.Capston.Services.OrderService;

public class OrderService : IOrderService
{
    // private readonly int _DefaultPageLimit = 5;

    private static readonly List<Order> _Orders = new();

    private static int NextId = 1; private readonly ILogger<OrderService> _logger;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IEventBus _events;

    public OrderService(
        ILogger<OrderService> logger,
        IHttpContextAccessor httpContextAccessor,
        IEventBus events)
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
        _events = events;
    }

    public Result<Order> Add(CreateOrderRequest req, User customer)
    {
        if (req.Qty <= 0)
            return Result<Order>.Failure(new Error
            {
                Code = "Invalid_Quantity",
                Message = "Quantity must be greater than zero."
            });

        var restaurant = Seed.Restaurants
            .FirstOrDefault(r => r.Id == req.RestaurantId && r.IsActive);

        if (restaurant is null)
            return Result<Order>.Failure(new Error
            {
                Code = "Restaurant_Not_Found",
                Message = "Restaurant not found or inactive."
            });

        var menuItem = Seed._MenuItems
            .FirstOrDefault(m => m.Id == req.MenuItemId);

        if (menuItem is null)
            return Result<Order>.Failure(new Error
            {
                Code = "Menu_Item_Not_Found",
                Message = "Menu item not found."
            });

        decimal total = menuItem.Price * req.Qty;

        var result = new Order()
        {
            Id = NextId++,
            CustomerId = customer.Id,
            CustomerPhone = customer.PhoneNumber,
            RestaurantId = restaurant.Id,
            MenuItemId = menuItem.Id,
            Area = req.Area,
            Qty = req.Qty,
            TotalAmount = total,
            PlacedOnUtc = DateTime.UtcNow
        };

        _Orders.Add(result);
        _events.Raise(new OrderPlaced(result.Id));
        var correlationId = _httpContextAccessor.HttpContext?.TraceIdentifier;

        _logger.LogInformation(
            "Order {OrderId} placed at Restaurant {RestaurantId}, Quantity: {Qty}, Total: {TotalAmount} ETB, CoreletionId: {correlationId}",
            result.Id,
            result.RestaurantId,
            result.Qty,
            result.TotalAmount,
            correlationId
        );

        return Result<Order>.Success(result);
    }

    public Order? GetByID(int id)
    {
        return _Orders.FirstOrDefault(o => o.Id == id);
    }

    public Result<Order> UpdateStatus(int id, OrderStatus status)
    {
        var order = _Orders.FirstOrDefault(o => o.Id == id);

        if (order is null)
        {
            return Result<Order>.Failure(new Error
            {
                Code = "Order_Not_Found",
                Message = "Order not found."
            });
        }

        order.Status = status;

        _events.Raise(new OrderStatusChanged(order.Id, order.Status));

        _logger.LogInformation(
            "Order {OrderId} status changed to {Status}",
            order.Id,
            order.Status);

        return Result<Order>.Success(order);
    }
}
