using tamrin1.InterFaces;

namespace tamrin1.MiddleWares;

public class AuthorizeMiddleware
{
    private readonly RequestDelegate _next;

    public AuthorizeMiddleware(RequestDelegate next)
    {
        _next = next;
    }
    public async Task InvokeAsync(HttpContext context, IAuthService authService)
    {
        // var endpoint = context.GetEndpoint();
        // var actionDescriptor = endpoint?.Metadata.GetMetadata<ControllerActionDescriptor>();
        // if (actionDescriptor?.ActionName == "Login" ||
        //     actionDescriptor?.ActionName == "Register")
        // var endPointName = endpoint?.DisplayName;
        var routeValues = context.Request.RouteValues;
        var actionName = routeValues["action"]?.ToString();
        if(actionName == "Login" || actionName == "Register")
        {
            await _next(context);
            return;
        }
        if (!context.Request.Headers.TryGetValue("Token", out var token))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Token not found.");
            return;
        } 
        if (!Guid.TryParse(token, out Guid guid))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Invalid Token.");
            return;
        }
        if (!authService.IsValidGuid(guid))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized.");
            return;
        }
        await _next(context);
    }
}