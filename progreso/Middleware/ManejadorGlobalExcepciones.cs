using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace progreso.Middleware;

/// <summary>
/// Atrapa cualquier excepción no controlada, la registra en el log y
/// devuelve un ProblemDetails (RFC 9457) sin exponer detalles internos.
/// </summary>
public sealed class ManejadorGlobalExcepciones(
    ILogger<ManejadorGlobalExcepciones> logger,
    IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Error no controlado en {Metodo} {Ruta}",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Ocurrió un error inesperado.",
                Detail = "Revisá el log del servidor para más información.",
            },
        });
    }
}
