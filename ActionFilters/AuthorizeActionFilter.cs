using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using tamrin1.InterFaces;

namespace tamrin1.ActionFilters;

public class AuthorizeActionFilter(IAuthService authService) : IActionFilter
{
    private readonly IAuthService _authService = authService;
    
    public void OnActionExecuting(ActionExecutingContext context)
    {
        var actionName = context.ActionDescriptor.RouteValues["action"];

        if (actionName == "Login" || actionName == "Register")
        {
            return;
        }
        if (!context.HttpContext.Request.Headers.TryGetValue("Token", out var token))
        {
            context.Result = new UnauthorizedResult();
            return;
        }
        if (!Guid.TryParse(token, out Guid guid))
        {
            context.Result = new UnauthorizedResult();
            return;
        }
        if (!_authService.IsValidGuid(guid))
        {
            context.Result = new UnauthorizedResult();
        }
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
    }
}