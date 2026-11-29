using Microsoft.AspNetCore.Mvc.Filters;

namespace AddisEats.Api.MiniProject.Capston.Filters;

public class AuditActionFilter : IActionFilter
{
    private readonly ILogger<AuditActionFilter> _logger;

    public AuditActionFilter(ILogger<AuditActionFilter> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        var actionName = context.ActionDescriptor.DisplayName;
        var argumentNames = context.ActionArguments.Keys;

        _logger.LogInformation(
            "Action {ActionName} called. Argument names: {ArgumentNames}",
            actionName,
            string.Join(", ", argumentNames));
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}