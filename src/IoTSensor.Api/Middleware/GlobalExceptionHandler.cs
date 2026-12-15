using FluentValidation;
using IoTSensor.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace IoTSensor.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = httpContext.TraceIdentifier;

        if (exception is ValidationException validationException)
        {
            logger.LogWarning("Validation failed for {Method} {Path} (TraceId: {TraceId}): {Errors}",
                httpContext.Request.Method,
                httpContext.Request.Path,
                traceId,
                string.Join("; ", validationException.Errors.Select(e => $"{e.PropertyName}: {e.ErrorMessage}")));

            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).Distinct().ToArray());

            var validationProblem = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Failed",
                Detail = "One or more validation errors occurred.",
                Instance = httpContext.Request.Path
            };
            validationProblem.Extensions["traceId"] = traceId;

            httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
            await httpContext.Response.WriteAsJsonAsync(validationProblem, cancellationToken);
            return true;
        }

        var (statusCode, title, detail, isServerError) = exception switch
        {
            NotFoundException notFound => (
                StatusCodes.Status404NotFound,
                "Resource Not Found",
                notFound.Message,
                false),
            BadRequestException badRequest => (
                StatusCodes.Status400BadRequest,
                "Bad Request",
                badRequest.Message,
                false),
            ConflictException conflict => (
                StatusCodes.Status409Conflict,
                "Conflict",
                conflict.Message,
                false),
            NpgsqlException or DbUpdateException => (
                StatusCodes.Status503ServiceUnavailable,
                "Database Error",
                "A database error occurred while processing the request. Please try again later.",
                true),
            _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred while processing the request.",
                true)
        };

        if (isServerError)
        {
            logger.LogError(exception,
                "Unhandled exception for {Method} {Path} (Status: {StatusCode}, TraceId: {TraceId}).",
                httpContext.Request.Method, httpContext.Request.Path, statusCode, traceId);
        }
        else
        {
            logger.LogWarning("Request error for {Method} {Path} (Status: {StatusCode}, TraceId: {TraceId}): {Message}",
                httpContext.Request.Method, httpContext.Request.Path, statusCode, traceId, detail);
        }

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = httpContext.Request.Path
        };
        problemDetails.Extensions["traceId"] = traceId;

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}
