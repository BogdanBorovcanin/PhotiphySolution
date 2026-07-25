using Microsoft.AspNetCore.Mvc;
using Photiphy.Application.Common.Exceptions;
using Photiphy.Domain.Common.Exceptions;

namespace Photiphy.Api.Middleware;

/// <summary>
/// Catches unhandled exceptions from the request pipeline and translates them
/// into a consistent RFC 7807 <see cref="ProblemDetails"/> response. Known
/// <see cref="PhotiphyException"/> types map to specific status codes; anything
/// else becomes a 500 whose details are hidden outside Development.
/// </summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Unhandled exception while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            var problemDetails = BuildProblemDetails(context, exception);

            context.Response.StatusCode = problemDetails.Status!.Value;

            // Serialize by runtime type so ValidationProblemDetails.Errors is not
            // dropped, and use the RFC 7807 media type.
            await context.Response.WriteAsJsonAsync(
                problemDetails,
                problemDetails.GetType(),
                options: null,
                contentType: "application/problem+json");
        }
    }

    private ProblemDetails BuildProblemDetails(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            ValidationException => (StatusCodes.Status400BadRequest, "One or more validation errors occurred."),
            UnauthorizedException => (StatusCodes.Status401Unauthorized, "Authentication is required."),
            ForbiddenAccessException => (StatusCodes.Status403Forbidden, "You do not have permission to perform this action."),
            NotFoundException => (StatusCodes.Status404NotFound, "The requested resource was not found."),
            ConflictException => (StatusCodes.Status409Conflict, "The request conflicts with the current state."),
            PhotiphyException => (StatusCodes.Status400BadRequest, "The request could not be processed."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
        };

        // Validation failures return the per-field errors dictionary.
        ProblemDetails problemDetails = exception is ValidationException validationException
            ? new ValidationProblemDetails(validationException.Errors.ToDictionary(
                error => error.Key, error => error.Value))
            : new ProblemDetails();

        problemDetails.Status = statusCode;
        problemDetails.Title = title;
        problemDetails.Type = $"https://httpstatuses.io/{statusCode}";
        problemDetails.Instance = context.Request.Path;
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;

        // Only leak the exception message for expected errors, or everywhere in Development.
        if (exception is PhotiphyException || environment.IsDevelopment())
        {
            problemDetails.Detail = exception.Message;
        }

        return problemDetails;
    }
}
