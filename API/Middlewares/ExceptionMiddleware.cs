using System.Net;
using System.Text.Json;
using API.Errors;

namespace API.Middlewares;

public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
{
    private static readonly JsonSerializerOptions _options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "{message}", ex.Message);
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            APIException response = env.IsDevelopment() ? new APIException(context.Response.StatusCode, ex.Message, ex.StackTrace) : new APIException(context.Response.StatusCode, ex.Message, "Internal server error");
            string json = JsonSerializer.Serialize(response, _options);
            await context.Response.WriteAsync(json);
        }
    }
}