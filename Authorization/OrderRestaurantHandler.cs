using System.Security.Claims;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.MiniProject.Capston.Authorization;

public class OrderRestaurantHandler : AuthorizationHandler<OrderOwnerRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderOwnerRequirement requirement,
        Order resource)
    {
        if (!context.User.IsInRole("Restaurant"))
            return Task.CompletedTask;

        var callerPhone =
            context.User.FindFirstValue(ClaimTypes.Name)
            ?? context.User.FindFirstValue("name")
            ?? context.User.FindFirstValue(ClaimTypes.MobilePhone)
            ?? context.User.FindFirstValue("phone");

        if (string.IsNullOrWhiteSpace(callerPhone))
            return Task.CompletedTask;

        var ownsRestaurant = Seed.Restaurants.Any(r =>
            r.Id == resource.RestaurantId
            && string.Equals(r.OwnerPhone, callerPhone, StringComparison.OrdinalIgnoreCase));

        if (ownsRestaurant)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}