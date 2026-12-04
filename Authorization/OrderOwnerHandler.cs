using System.Security.Claims;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Api.MiniProject.Capston.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.MiniProject.Capston.Authorization;

public class OrderOwnerHandler : AuthorizationHandler<OrderOwnerRequirement, Order>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        OrderOwnerRequirement requirement,
        Order resource)
    {
        var callerPhone =
            context.User.FindFirstValue(ClaimTypes.Name)
            ?? context.User.FindFirstValue("name")
            ?? context.User.FindFirstValue(ClaimTypes.MobilePhone)
            ?? context.User.FindFirstValue("phone");

        var isOrderOwner =
            !string.IsNullOrWhiteSpace(callerPhone)
            && string.Equals(resource.CustomerPhone, callerPhone, StringComparison.OrdinalIgnoreCase);

        var isRestaurantOwner =
            context.User.IsInRole("Restaurant")
            && !string.IsNullOrWhiteSpace(callerPhone)
            && Seed.Restaurants.Any(r =>
                r.Id == resource.RestaurantId
                && string.Equals(r.OwnerPhone, callerPhone, StringComparison.OrdinalIgnoreCase));

        if (isOrderOwner || isRestaurantOwner)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}