using System.Text.Json;
using FluentValidation;
using Insurance.Application.Exceptions;

namespace Insurance.Api.Middleware;

// Middleware que captura excepciones no controladas y devuelve Problem Details simplificado en JSON.
// Mapea excepciones de Application (NotFound, Unauthorized, Conflict) y ValidationException de FluentValidation.
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await WriteErrorResponseAsync(context, ex);
        }
    }

    // Elige status HTTP y cuerpo según el tipo de excepción (patrón switch por tipo concreto).
    private static Task WriteErrorResponseAsync(HttpContext context, Exception exception)
    {
        var traceId = context.TraceIdentifier;
        int status;
        object body;

        switch (exception)
        {
            case ValidationException validationException:
                status = StatusCodes.Status400BadRequest;
                body = new
                {
                    traceId,
                    title = "Validation failed",
                    errors = validationException.Errors.Select(e => new { field = e.PropertyName, message = e.ErrorMessage })
                };
                break;
            case NotFoundException notFound:
                status = StatusCodes.Status404NotFound;
                body = new { traceId, title = "Not found", detail = notFound.Message };
                break;
            case UnauthorizedAppException unauthorized:
                status = StatusCodes.Status401Unauthorized;
                body = new { traceId, title = "Unauthorized", detail = unauthorized.Message };
                break;
            case ConflictException conflict:
                status = StatusCodes.Status409Conflict;
                body = new { traceId, title = "Conflict", detail = conflict.Message };
                break;
            case InvalidOperationException invalidOperation:
                status = StatusCodes.Status503ServiceUnavailable;
                body = new { traceId, title = "Service unavailable", detail = invalidOperation.Message };
                break;
            default:
                status = StatusCodes.Status500InternalServerError;
                body = new { traceId, title = "Server error", detail = "An unexpected error occurred." };
                break;
        }

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = status;
        return context.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOptions));
    }
}
