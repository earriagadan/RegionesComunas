using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;

namespace API.Infrastructure;

/// <summary>
/// Manejo global de excepciones no controladas (se ejecuta dentro del middleware
/// UseExceptionHandler). Registra el error completo en el log y responde 500 con
/// un ProblemDetails genérico que incluye el traceId para correlacionarlo, sin
/// exponer mensajes internos ni stack traces al cliente.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetails, ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        // El cliente cerró la conexión: no es un error del servidor y no hay a quién responder.
        if (exception is OperationCanceledException && httpContext.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation("Petición cancelada por el cliente: {Method} {Path}.",
                httpContext.Request.Method, httpContext.Request.Path);
            return true;
        }

        _logger.LogError(exception, "Error no controlado en {Method} {Path}.",
            httpContext.Request.Method, httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails =
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Error interno del servidor.",
                Detail = "Ocurrió un error inesperado. Si el problema persiste, informe el traceId.",
                // Mismo identificador que aparece en el log, para correlacionar.
                Extensions = { ["traceId"] = Activity.Current?.Id ?? httpContext.TraceIdentifier }
            }
        });
    }
}
