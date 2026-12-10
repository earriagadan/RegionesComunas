using DataAccess.Entities;

namespace DataAccess.Repositories;

public interface IRegionRepository
{
    Task<IReadOnlyList<Region>> ListarAsync(CancellationToken cancellationToken = default);

    /// <returns>La región, o null si no existe.</returns>
    Task<Region?> ObtenerPorIdAsync(int idRegion, CancellationToken cancellationToken = default);
}
