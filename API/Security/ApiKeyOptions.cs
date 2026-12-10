using System.ComponentModel.DataAnnotations;

namespace API.Security;

/// <summary>
/// Configuración de la API Key. El valor NO va en appsettings.json: se define con
/// User Secrets (desarrollo) o con la variable de entorno ApiKey__Key.
/// </summary>
public sealed class ApiKeyOptions
{
    public const string SectionName = "ApiKey";
    public const string HeaderName = "X-API-Key";

    [Required(ErrorMessage = "No se configuró 'ApiKey:Key' (User Secrets o variable de entorno ApiKey__Key).")]
    [MinLength(32, ErrorMessage = "'ApiKey:Key' debe tener al menos 32 caracteres.")]
    public string Key { get; init; } = string.Empty;
}
