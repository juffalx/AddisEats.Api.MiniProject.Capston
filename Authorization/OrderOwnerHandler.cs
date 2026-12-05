
using System.Security.Claims;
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
        var userIdValue =
            context.User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? context.User.FindFirstValue("sub");

        if (int.TryParse(userIdValue, out var userId)
            && resource.CustomerId == userId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
