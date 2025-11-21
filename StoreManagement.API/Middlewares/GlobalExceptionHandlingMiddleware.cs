using System.Text.Json;

namespace StoreManagement.API.Middlewares;

public class GlobalExceptionHandlingMiddleware : IMiddleware
{
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try
        {
            await next(context);
        }
        catch (Exception e)
        {

            _logger.LogError(e, "An error occurred while processing the request.");
            await HandleExceptionAsync(context, e);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var statusCode = GetStatusCode(exception);
        var response = new
        {
            title = GetTitle(exception),
            statusCode,
            detail = exception.Message,
        };
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;


        var serializedResponse = JsonSerializer.Serialize(response);
        _logger.LogError("Error during transaction execution: {SerializedResponse}", serializedResponse);

        await context.Response.WriteAsync(serializedResponse);
    }

    private static int GetStatusCode(Exception exception) =>
        exception switch
        {
            UnauthorizedAccessException => StatusCodes.Status401Unauthorized,
            ArgumentNullException => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError,
        };

    private static string GetTitle(Exception exception) =>
        exception switch
        {
            UnauthorizedAccessException _ => "Unauthorized",
            _ => "Server Error"
        };
}