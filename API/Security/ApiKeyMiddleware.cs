using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;

namespace API.Security;

/// <summary>
/// Exige el header X-API-Key en todas las peticiones a la API. Responde 401 con
/// ProblemDetails si falta o no coincide. La comparación es de tiempo constante
/// para no filtrar información por diferencias de tiempo de respuesta.
/// </summary>
public sealed class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly byte[] _apiKey;
    private readonly ILogger<ApiKeyMiddleware> _logger;

    public ApiKeyMiddleware(RequestDelegate next, IOptions<ApiKeyOptions> options, ILogger<ApiKeyMiddleware> logger)
    {
        _next = next;
        _apiKey = Encoding.UTF8.GetBytes(options.Value.Key);
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IProblemDetailsService problemDetails)
    {
        if (context.Request.Headers.TryGetValue(ApiKeyOptions.HeaderName, out var recibida)
            && CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(recibida.ToString()), _apiKey))
        {
            await _next(context);
            return;
        }

        // Nunca se registra el valor recibido.
        _logger.LogWarning(
            "Petición rechazada por API Key ausente o inválida: {Method} {Path} desde {RemoteIp}.",
            context.Request.Method, context.Request.Path, context.Connection.RemoteIpAddress);

        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await problemDetails.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails =
            {
                Status = StatusCodes.Status401Unauthorized,
                Detail = $"Falta el header {ApiKeyOptions.HeaderName} o su valor no es válido."
            }
        });
    }
}
