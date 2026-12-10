using API.Dtos;

namespace API.Services;

public interface IComunaService
{
    Task<Resultado<IReadOnlyList<ComunaDto>>> ListarPorRegionAsync(int idRegion, CancellationToken cancellationToken);

    Task<Resultado<ComunaDto>> ObtenerAsync(int idRegion, int idComuna, CancellationToken cancellationToken);

    /// <returns>La comuna actualizada, leída nuevamente desde la base de datos.</returns>
    Task<Resultado<ComunaDto>> ActualizarAsync(int idRegion, ComunaActualizarDto datos, CancellationToken cancellationToken);
}
