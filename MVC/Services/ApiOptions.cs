using System.ComponentModel.DataAnnotations;

namespace MVC.Services;

/// <summary>
/// Conexión con la API REST. BaseUrl va en appsettings.json; ApiKey es un
/// secreto y se define con User Secrets o con la variable de entorno Api__ApiKey.
/// </summary>
public sealed class ApiOptions
{
    public const string SectionName = "Api";
    public const string ApiKeyHeader = "X-API-Key";

    [Required(ErrorMessage = "No se configuró 'Api:BaseUrl'.")]
    [Url(ErrorMessage = "'Api:BaseUrl' debe ser una URL válida.")]
    public string BaseUrl { get; init; } = string.Empty;

    [Required(ErrorMessage = "No se configuró 'Api:ApiKey' (User Secrets o variable de entorno Api__ApiKey).")]
    [MinLength(32, ErrorMessage = "'Api:ApiKey' debe tener al menos 32 caracteres.")]
    public string ApiKey { get; init; } = string.Empty;

    [Range(1, 120)]
    public int TimeoutSegundos { get; init; } = 15;
}
