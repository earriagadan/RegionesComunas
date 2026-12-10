using API.Dtos;

namespace API.Services;

public interface IRegionService
{
    Task<IReadOnlyList<RegionDto>> ListarAsync(CancellationToken cancellationToken);

    Task<Resultado<RegionDto>> ObtenerAsync(int idRegion, CancellationToken cancellationToken);
}
