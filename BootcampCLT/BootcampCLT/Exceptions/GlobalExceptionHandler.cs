using BootcampCLT.Domain.Exceptions;
using BootcampCLT.Application.Exceptions;
using FluentValidation;
using Npgsql;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BootcampCLT.Exceptions;

// Centraliza el tratamiento de excepciones de la API.
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = new ProblemDetails
        {
            Instance = httpContext.Request.Path
        };

        // Excepciones relacionadas con las reglas del negocio.
        if (exception is DomainException)
        {
            problem.Status = StatusCodes.Status400BadRequest;
            problem.Title = "Business validation error";
            problem.Detail = exception.Message;

            _logger.LogWarning(
                "Business validation failed: {Message}",
                exception.Message);
        }
        else if (exception is ValidationException validation)
        {
            problem.Status = StatusCodes.Status400BadRequest;
            problem.Title = "Request validation failed";
            problem.Detail = "One or more fields are invalid.";
            problem.Extensions["errors"] = validation.Errors.GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            _logger.LogWarning("Request validation failed for {Path}", httpContext.Request.Path);
        }
        else if (exception is ProductNameConflictException)
        {
            problem.Status = StatusCodes.Status409Conflict;
            problem.Title = "Product name conflict";
            problem.Detail = exception.Message;
            _logger.LogWarning("Duplicate product name rejected at {Path}", httpContext.Request.Path);
        }
        else if (IsDatabaseUnavailable(exception))
        {
            problem.Status = StatusCodes.Status503ServiceUnavailable;
            problem.Title = "Database unavailable";
            problem.Detail = "Please retry later.";
            _logger.LogError(exception, "Database unavailable at {Path}", httpContext.Request.Path);
        }
        else
        {
            // Errores inesperados del servidor.
            problem.Status =
                StatusCodes.Status500InternalServerError;

            problem.Title = "Internal server error";
            problem.Detail = "An unexpected error occurred.";

            _logger.LogError(
                exception,
                "An unexpected error occurred in {Path}",
                httpContext.Request.Path);
        }

        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        // Devuelve una respuesta HTTP estandarizada.
        httpContext.Response.StatusCode = problem.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }

    private static bool IsDatabaseUnavailable(Exception exception)
    {
        for (Exception? current = exception; current is not null; current = current.InnerException)
        {
            if (current is NpgsqlException { IsTransient: true }) return true;
        }
        return false;
    }
}
