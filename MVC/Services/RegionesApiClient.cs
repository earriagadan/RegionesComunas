using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using MVC.Models;

namespace MVC.Services;

/// <summary>
/// Cliente tipado de la API. El HttpClient lo crea IHttpClientFactory (ver
/// Program.cs), que ya trae la URL base, el header X-API-Key y el timeout, y
/// administra el ciclo de vida de los handlers (evita agotar sockets y respeta
/// cambios de DNS).
/// </summary>
public sealed class RegionesApiClient : IRegionesApiClient
{
    private readonly HttpClient _http;
    private readonly ILogger<RegionesApiClient> _logger;

    public RegionesApiClient(HttpClient http, ILogger<RegionesApiClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<IReadOnlyList<RegionModel>> ListarRegionesAsync(CancellationToken cancellationToken) =>
        await GetAsync<List<RegionModel>>("region", cancellationToken) ?? new List<RegionModel>();

    public Task<RegionModel?> ObtenerRegionAsync(int idRegion, CancellationToken cancellationToken) =>
        GetAsync<RegionModel>($"region/{idRegion}", cancellationToken);

    public async Task<IReadOnlyList<ComunaModel>?> ListarComunasAsync(int idRegion, CancellationToken cancellationToken) =>
        await GetAsync<List<ComunaModel>>($"region/{idRegion}/comuna", cancellationToken);

    public Task<ComunaModel?> ObtenerComunaAsync(int idRegion, int idComuna, CancellationToken cancellationToken) =>
        GetAsync<ComunaModel>($"region/{idRegion}/comuna/{idComuna}", cancellationToken);

    public async Task<ResultadoGuardado> ActualizarComunaAsync(int idRegion, ComunaActualizarModel datos, CancellationToken cancellationToken)
    {
        using var response = await _http.PostAsJsonAsync($"region/{idRegion}/comuna", datos, cancellationToken);

        switch (response.StatusCode)
        {
            case HttpStatusCode.OK:
                var comuna = await response.Content.ReadFromJsonAsync<ComunaModel>(cancellationToken)
                             ?? throw new ApiException(response.StatusCode, "La API respondió 200 sin contenido.");
                return ResultadoGuardado.Correcto(comuna);

            case HttpStatusCode.BadRequest:
                // Errores por campo (validación de la API) o mensaje general de negocio.
                var validacion = await LeerProblemaAsync<ValidationProblemDetails>(response, cancellationToken);
                _logger.LogWarning("La API rechazó la actualización de la comuna {IdComuna}: {Detalle}",
                    datos.IdComuna, validacion?.Detail ?? validacion?.Title);
                return ResultadoGuardado.Rechazado(validacion?.Detail ?? "La API rechazó los datos enviados.", validacion?.Errors.AsReadOnly());

            case HttpStatusCode.NotFound:
                var problema = await LeerProblemaAsync<ProblemDetails>(response, cancellationToken);
                _logger.LogWarning("La API no encontró la comuna {IdComuna} en la región {IdRegion}.", datos.IdComuna, idRegion);
                return ResultadoGuardado.Rechazado(problema?.Detail ?? "La comuna o la región no existen.");

            default:
                throw CrearExcepcion(response, $"POST region/{idRegion}/comuna");
        }
    }

    /// <summary>GET que devuelve null ante 404 y lanza ApiException ante cualquier otro error.</summary>
    private async Task<T?> GetAsync<T>(string ruta, CancellationToken cancellationToken) where T : class
    {
        using var response = await _http.GetAsync(ruta, cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        if (!response.IsSuccessStatusCode)
            throw CrearExcepcion(response, $"GET {ruta}");

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
    }

    /// <summary>Lee un ProblemDetails; si el cuerpo no es JSON válido devuelve null en vez de fallar.</summary>
    private static async Task<T?> LeerProblemaAsync<T>(HttpResponseMessage response, CancellationToken cancellationToken) where T : class
    {
        try
        {
            return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
        }
        catch (System.Text.Json.JsonException)
        {
            return null;
        }
    }

    private static ApiException CrearExcepcion(HttpResponseMessage response, string operacion) =>
        new(response.StatusCode, $"La API respondió {(int)response.StatusCode} ({response.StatusCode}) a {operacion}.");
}
