using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Services.OrderService;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public class OrderPlacedEmailHandler : IEventHandler<OrderPlaced>
{
    private readonly IOrderService _orders;
    private readonly ITemplateRenderer _templates;
    private readonly IEmailSender _email;
    private readonly ILogger<OrderPlacedEmailHandler> _logger;

    public OrderPlacedEmailHandler(
        IOrderService orders,
        ITemplateRenderer templates,
        IEmailSender email,
        ILogger<OrderPlacedEmailHandler> logger)
    {
        _orders = orders;
        _templates = templates;
        _email = email;
        _logger = logger;
    }

    public async Task HandleAsync(OrderPlaced e, CancellationToken ct)
    {
        var order = _orders.GetByID(e.OrderId);

        if (order is null)
        {
            return;
        }

        var customer = Seed._User.FirstOrDefault(u => u.Id == order.CustomerId);

        if (customer is null || string.IsNullOrWhiteSpace(customer.Email))
        {
            return;
        }

        var values = new Dictionary<string, string>
        {
            ["CustomerName"] = customer.Name,
            ["OrderRef"] = Formatting.Reference(order.Id, order.PlacedOnUtc),
            ["TotalEtb"] = Formatting.Etb(order.TotalAmount),
            ["PlacedAt"] = Formatting.LocalTime(order.PlacedOnUtc)
        };

        var message = new EmailMessage(
    customer.Email,
    "Your Addis Eats order is confirmed",
    _templates.RenderHtml("order-confirmed", "en", values),
    _templates.RenderText("order-confirmed", "en", values),
    $"order-placed-{order.Id}-customer");

        var result = await _email.SendAsync(message, ct);

        if (result.IsSuccess)
        {
            _logger.LogInformation("Confirmation sent for order {OrderId}", order.Id);
        }
        else
        {
            _logger.LogWarning(
                "Confirmation failed for order {OrderId} with {ErrorCode}",
                order.Id,
                result.Error!.Code);
        }
    }
}