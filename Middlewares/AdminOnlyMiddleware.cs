using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
 
public class AdminOnlyMiddleware
{
    private readonly RequestDelegate _next;
    public AdminOnlyMiddleware(RequestDelegate next)
    {
        _next = next;
    }
 
    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLower();
        if (path != null &&
            (path.Contains("/adminbooks") || path.Contains("/create") ||
             path.Contains("/edit") || path.Contains("/delete") || path.StartsWith("/admin")))
        {
            var role = context.Session.GetString("Role");
            if (role != "Admin")
            {
                context.Response.Redirect("/Home");
                return;
            }
        }
        await _next(context);
    }
}