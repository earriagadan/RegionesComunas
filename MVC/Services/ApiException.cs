using System.Net;

namespace MVC.Services;

/// <summary>
/// Respuesta inesperada de la API (401, 5xx, etc.). No se muestra al usuario:
/// la captura el manejador global de excepciones, que la registra y muestra la
/// página de error.
/// </summary>
public sealed class ApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public ApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }
}
