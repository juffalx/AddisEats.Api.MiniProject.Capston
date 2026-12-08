namespace AddisEats.Models;

public class MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public decimal Price { get; set; }
    public int RestaurantId { get; set; }
    public string? PhotoStoredName { get; set; }
    public string? PhotoOriginalName { get; set; }
}