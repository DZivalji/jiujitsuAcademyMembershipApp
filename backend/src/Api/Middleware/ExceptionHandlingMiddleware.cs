using System.Diagnostics;
using FluentValidation;
using JiuJitsuAcademyMembershipApp.Api.Errors;
using JiuJitsuAcademyMembershipApp.Domain.Exceptions;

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
        catch (InvalidCredentialsException)
        {
            await HandleKnownExceptionAsync(
                context,
                StatusCodes.Status401Unauthorized,
                ApiErrorCodes.InvalidCredentials,
                "The email or password is incorrect.");
        }
        catch (AdminAccountDisabledException)
        {
            await HandleKnownExceptionAsync(
                context,
                StatusCodes.Status403Forbidden,
                ApiErrorCodes.AccountDisabled,
                "This admin account is disabled.");
        }
        catch (InvalidRefreshTokenException)
        {
            await HandleKnownExceptionAsync(
                context,
                StatusCodes.Status401Unauthorized,
                ApiErrorCodes.InvalidRefreshToken,
                "The refresh token is invalid.");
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

        await context.Response.WriteAsJsonAsync(ApiErrorFactory.Create(
            ApiErrorCodes.ValidationError,
            "One or more fields are invalid.",
            exception.Errors
                .Where(error => error is not null)
                .Select(error => new ApiErrorDetail
                {
                    Field = error.PropertyName,
                    Message = error.ErrorMessage
                })
                .ToArray()));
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

        await context.Response.WriteAsJsonAsync(ApiErrorFactory.Create(
            ApiErrorCodes.InternalServerError,
            "An unexpected error occurred."));
    }

    private async Task HandleKnownExceptionAsync(
        HttpContext context,
        int statusCode,
        string code,
        string message)
    {
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(ApiErrorFactory.Create(code, message));
    }
}
