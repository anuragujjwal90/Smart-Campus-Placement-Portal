using System.Net;
using System.Text.Json;
namespace SmartCampusPlacementPortal.Services;
public class ApiExceptionMiddleware
{
    private readonly RequestDelegate _next;
    public ApiExceptionMiddleware(RequestDelegate next) => _next = next;
    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { message = "An unexpected error occurred.", detail = context.RequestServices.GetRequiredService<IHostEnvironment>().IsDevelopment() ? ex.Message : null }));
        }
    }
}
