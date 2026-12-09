using BootcampCLT.Domain.Exceptions;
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

        // Devuelve una respuesta HTTP estandarizada.
        httpContext.Response.StatusCode = problem.Status.Value;

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            options: null,
            contentType: "application/problem+json",
            cancellationToken: cancellationToken);

        return true;
    }
}