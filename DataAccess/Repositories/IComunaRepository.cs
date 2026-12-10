using DataAccess.Entities;

namespace DataAccess.Repositories;

public interface IComunaRepository
{
    Task<IReadOnlyList<Comuna>> ListarPorRegionAsync(int idRegion, CancellationToken cancellationToken = default);

    /// <returns>La comuna, o null si no existe o no pertenece a la región indicada.</returns>
    Task<Comuna?> ObtenerPorIdAsync(int idRegion, int idComuna, CancellationToken cancellationToken = default);

    Task<ResultadoActualizacion> ActualizarAsync(ComunaActualizacion comuna, CancellationToken cancellationToken = default);
}
