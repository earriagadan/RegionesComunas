using MVC.Models;

namespace MVC.Services;

/// <summary>Cliente de la API REST de regiones y comunas.</summary>
public interface IRegionesApiClient
{
    Task<IReadOnlyList<RegionModel>> ListarRegionesAsync(CancellationToken cancellationToken);

    /// <returns>La región, o null si la API responde 404.</returns>
    Task<RegionModel?> ObtenerRegionAsync(int idRegion, CancellationToken cancellationToken);

    /// <returns>Las comunas, o null si la región no existe (404).</returns>
    Task<IReadOnlyList<ComunaModel>?> ListarComunasAsync(int idRegion, CancellationToken cancellationToken);

    /// <returns>La comuna, o null si no existe en la región (404).</returns>
    Task<ComunaModel?> ObtenerComunaAsync(int idRegion, int idComuna, CancellationToken cancellationToken);

    Task<ResultadoGuardado> ActualizarComunaAsync(int idRegion, ComunaActualizarModel datos, CancellationToken cancellationToken);
}
