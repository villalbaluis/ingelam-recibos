using IngelamAPI.Application.Common.Exceptions;
using IngelamAPI.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace IngelamAPI.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    private readonly RequestDelegate _next = next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger = logger;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status404NotFound, "Resource not found", ex.Message);
        }
        catch (ConflictException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status409Conflict, "Conflict", ex.Message);
        }
        catch (DomainException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status409Conflict, "Business rule conflict", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An unhandled error occurred.");
            await WriteProblemDetails(context, StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblemDetails(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        await context.Response.WriteAsJsonAsync(problem);
    }
}