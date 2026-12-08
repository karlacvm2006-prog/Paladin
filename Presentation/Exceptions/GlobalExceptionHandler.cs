using Application.Exceptions;
using Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Exceptions;

public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            DomainException or BadHttpRequestException => (StatusCodes.Status400BadRequest, "Regla de negocio"),
            CredencialesInvalidasException or TokenInvalidoException => (StatusCodes.Status401Unauthorized, "No autorizado"),
            CuentaInhabilitadaException => (StatusCodes.Status403Forbidden, "Acceso denegado"),
            PersonalNoEncontradoException
                or UsuarioNoEncontradoException
                or RolNoEncontradoException
                or PermisoNoEncontradoException
                or AsignacionNoEncontradaException => (StatusCodes.Status404NotFound, "No encontrado"),
            DuplicadoException
                or ConflictoException
                or AsignacionDuplicadaException => (StatusCodes.Status409Conflict, "Conflicto"),
            _ => (StatusCodes.Status500InternalServerError, "Error no controlado")
        };

        if (status == StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Error no controlado");

        var problemDetails = new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = status == StatusCodes.Status500InternalServerError
                ? "Ocurrió un error inesperado."
                : exception.Message
        };

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}
