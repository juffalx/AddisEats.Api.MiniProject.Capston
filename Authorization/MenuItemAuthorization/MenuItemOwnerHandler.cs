using System.Security.Claims;
using AddisEats.Api.MiniProject.Capston.Datas;
using AddisEats.Models;
using Microsoft.AspNetCore.Authorization;

namespace AddisEats.Api.MiniProject.Capston.Authorization;

public class MenuItemOwnerHandler
    : AuthorizationHandler<MenuItemOwnerRequirement, MenuItem>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        MenuItemOwnerRequirement requirement,
        MenuItem resource)
    {
        var userIdValue =
            context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");

        if (!int.TryParse(userIdValue, out var userId))
            return Task.CompletedTask;

        var user = Seed._User.FirstOrDefault(u => u.Id == userId);

        if (user is null)
            return Task.CompletedTask;

        var restaurant = Seed.Restaurants.FirstOrDefault(
    r => r.OwnerPhone == user.PhoneNumber);


        if (restaurant is not null &&
            restaurant.Id == resource.RestaurantId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}