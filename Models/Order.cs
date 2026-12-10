namespace AddisEats.Api.MiniProject.Capston.Models;

public class Order
{
    public int Id { get; set; }

    public int CustomerId { get; set; }
    public string CustomerPhone { get; set; } = string.Empty;

    public int RestaurantId { get; set; }
    public int MenuItemId { get; set; }
    public string Area { get; set; } = string.Empty;
    public int Qty { get; set; }
    public decimal TotalAmount { get; set; }
    // In Order.cs
    public string? ConfirmationPhotoStoredName { get; set; }
    public string? ConfirmationPhotoOriginalName { get; set; }
    public DateTime PlacedOnUtc { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Placed;
}