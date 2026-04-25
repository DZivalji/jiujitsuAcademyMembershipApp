using System.Diagnostics;
using FluentValidation;
using JiuJitsuAcademyMembershipApp.Api.Errors;

namespace JiuJitsuAcademyMembershipApp.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException exception)
        {
            await HandleValidationExceptionAsync(context, exception);
        }
        catch (Exception exception) when (!context.RequestAborted.IsCancellationRequested)
        {
            await HandleUnhandledExceptionAsync(context, exception);
        }
    }

    private async Task HandleValidationExceptionAsync(
        HttpContext context,
        ValidationException exception)
    {
        logger.LogWarning(
            "Validation failed for {Method} {Path}. TraceId: {TraceId}. ErrorCount: {ErrorCount}",
            context.Request.Method,
            context.Request.Path,
            Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier,
            exception.Errors.Count());

        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        await context.Response.WriteAsJsonAsync(new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = ApiErrorCodes.ValidationError,
                Message = "One or more fields are invalid.",
                Details = exception.Errors
                    .Where(error => error is not null)
                    .Select(error => new ApiErrorDetail
                    {
                        Field = error.PropertyName,
                        Message = error.ErrorMessage
                    })
                    .ToArray()
            }
        });
    }

    private async Task HandleUnhandledExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        logger.LogError(
            exception,
            "Unhandled exception for {Method} {Path}. TraceId: {TraceId}",
            context.Request.Method,
            context.Request.Path,
            Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;

        await context.Response.WriteAsJsonAsync(new ApiErrorResponse
        {
            Error = new ApiError
            {
                Code = ApiErrorCodes.InternalServerError,
                Message = "An unexpected error occurred.",
                Details = []
            }
        });
    }
}
