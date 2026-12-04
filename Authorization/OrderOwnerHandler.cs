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
        var callerPhone =
            context.User.FindFirstValue(ClaimTypes.Name)
            ?? context.User.FindFirstValue("name")
            ?? context.User.FindFirstValue(ClaimTypes.MobilePhone)
            ?? context.User.FindFirstValue("phone");

        if (!string.IsNullOrWhiteSpace(callerPhone)
            && string.Equals(resource.CustomerPhone, callerPhone, StringComparison.OrdinalIgnoreCase))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}