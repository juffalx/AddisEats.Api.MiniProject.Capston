using AddisEats.Api.MiniProject.Capston.Models;

namespace AddisEats.Api.MiniProject.Capston.Notifications;

public record OrderStatusChanged(
    int OrderId,
    OrderStatus Status
    );