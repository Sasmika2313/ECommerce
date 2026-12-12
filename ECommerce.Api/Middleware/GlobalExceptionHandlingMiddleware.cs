
using System.Runtime.ExceptionServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Middleware;

public class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException)
            when (context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "Client cancelled request. Path: {Path}",
                context.Request.Path);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(
                exception,
                "Exception occurred after response started.");

            ExceptionDispatchInfo.Capture(exception).Throw();
            return;
        }

        var (status, title, detail) = exception switch
        {
            ArgumentException =>
                (400, "Invalid Request", exception.Message),

            KeyNotFoundException =>
                (404, "Resource Not Found", exception.Message),

            UnauthorizedAccessException =>
                (403, "Forbidden", exception.Message),

            InvalidOperationException =>
                (400, "Invalid Operation", exception.Message),

            DbUpdateException =>
                (409, "Database Conflict",
                    "The operation could not be completed because of a data conflict."),

            _ =>
                (500, "Internal Server Error",
                    "An unexpected error occurred. Please try again later.")
        };

        if (status >= 500)
        {
            _logger.LogError(
                exception,
                "Server error. Method: {Method}, Path: {Path}, TraceId: {TraceId}",
                context.Request.Method,
                context.Request.Path,
                context.TraceIdentifier);
        }
        else
        {
            _logger.LogWarning(
                "Request failed. Status: {Status}, Method: {Method}, Path: {Path}",
                status,
                context.Request.Method,
                context.Request.Path);
        }

        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(
            problem,
            cancellationToken: context.RequestAborted);
    }
}
