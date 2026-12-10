using API.Dtos;
using DataAccess.Entities;
using DataAccess.Repositories;

namespace API.Services;

public sealed class ComunaService : IComunaService
{
    private readonly IComunaRepository _comunas;
    private readonly IRegionRepository _regiones;
    private readonly ILogger<ComunaService> _logger;

    public ComunaService(IComunaRepository comunas, IRegionRepository regiones, ILogger<ComunaService> logger)
    {
        _comunas = comunas;
        _regiones = regiones;
        _logger = logger;
    }

    public async Task<Resultado<IReadOnlyList<ComunaDto>>> ListarPorRegionAsync(int idRegion, CancellationToken cancellationToken)
    {
        // Distingue "la región no existe" (404) de "la región no tiene comunas" (200 con lista vacía).
        if (!await RegionExisteAsync(idRegion, cancellationToken))
            return Resultado<IReadOnlyList<ComunaDto>>.NoEncontrado(Mensajes.RegionNoExiste(idRegion));

        var comunas = await _comunas.ListarPorRegionAsync(idRegion, cancellationToken);
        return Resultado<IReadOnlyList<ComunaDto>>.Exito(comunas.Select(c => c.ToDto()).ToList());
    }

    public async Task<Resultado<ComunaDto>> ObtenerAsync(int idRegion, int idComuna, CancellationToken cancellationToken)
    {
        var comuna = await _comunas.ObtenerPorIdAsync(idRegion, idComuna, cancellationToken);
        if (comuna is not null)
            return Resultado<ComunaDto>.Exito(comuna.ToDto());

        // Solo ante un fallo se consulta la región, para dar un mensaje preciso.
        var mensaje = await RegionExisteAsync(idRegion, cancellationToken)
            ? Mensajes.ComunaNoExisteEnRegion(idRegion, idComuna)
            : Mensajes.RegionNoExiste(idRegion);

        _logger.LogInformation("Comuna {IdComuna} de la región {IdRegion} no encontrada.", idComuna, idRegion);
        return Resultado<ComunaDto>.NoEncontrado(mensaje);
    }

    public async Task<Resultado<ComunaDto>> ActualizarAsync(int idRegion, ComunaActualizarDto datos, CancellationToken cancellationToken)
    {
        var idComuna = datos.IdComuna!.Value;
        var resultado = await _comunas.ActualizarAsync(datos.ToEntity(idRegion), cancellationToken);

        switch (resultado)
        {
            case ResultadoActualizacion.Actualizada:
                _logger.LogInformation(
                    "Comuna {IdComuna} de la región {IdRegion} actualizada: Superficie={Superficie}, Poblacion={Poblacion}, Densidad={Densidad}.",
                    idComuna, idRegion, datos.Superficie, datos.Poblacion, datos.Densidad);
                return await ObtenerAsync(idRegion, idComuna, cancellationToken);

            case ResultadoActualizacion.RegionNoExiste:
                _logger.LogWarning("Actualización rechazada: la región {IdRegion} no existe.", idRegion);
                return Resultado<ComunaDto>.NoEncontrado(Mensajes.RegionNoExiste(idRegion));

            case ResultadoActualizacion.ComunaNoExisteEnRegion:
                _logger.LogWarning("Actualización rechazada: la comuna {IdComuna} no pertenece a la región {IdRegion}.", idComuna, idRegion);
                return Resultado<ComunaDto>.NoEncontrado(Mensajes.ComunaNoExisteEnRegion(idRegion, idComuna));

            case ResultadoActualizacion.DatosInvalidos:
                _logger.LogWarning("Actualización rechazada por datos inválidos para la comuna {IdComuna}.", idComuna);
                return Resultado<ComunaDto>.DatosInvalidos("Los datos de la comuna no son válidos.");

            default:
                throw new InvalidOperationException($"Resultado de actualización no contemplado: {resultado}.");
        }
    }

    private async Task<bool> RegionExisteAsync(int idRegion, CancellationToken cancellationToken) =>
        await _regiones.ObtenerPorIdAsync(idRegion, cancellationToken) is not null;
}
