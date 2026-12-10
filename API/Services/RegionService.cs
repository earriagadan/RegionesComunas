using API.Dtos;
using DataAccess.Repositories;

namespace API.Services;

public sealed class RegionService : IRegionService
{
    private readonly IRegionRepository _regiones;
    private readonly ILogger<RegionService> _logger;

    public RegionService(IRegionRepository regiones, ILogger<RegionService> logger)
    {
        _regiones = regiones;
        _logger = logger;
    }

    public async Task<IReadOnlyList<RegionDto>> ListarAsync(CancellationToken cancellationToken)
    {
        var regiones = await _regiones.ListarAsync(cancellationToken);
        return regiones.Select(r => r.ToDto()).ToList();
    }

    public async Task<Resultado<RegionDto>> ObtenerAsync(int idRegion, CancellationToken cancellationToken)
    {
        var region = await _regiones.ObtenerPorIdAsync(idRegion, cancellationToken);
        if (region is null)
        {
            _logger.LogInformation("Región {IdRegion} no encontrada.", idRegion);
            return Resultado<RegionDto>.NoEncontrado(Mensajes.RegionNoExiste(idRegion));
        }

        return Resultado<RegionDto>.Exito(region.ToDto());
    }
}
