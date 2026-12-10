using API.Dtos;
using API.Services;
using API.Validation;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("region/{idRegion:int}/comuna")]
public sealed class ComunaController : ApiControllerBase
{
    private readonly IComunaService _comunaService;

    public ComunaController(IComunaService comunaService)
    {
        _comunaService = comunaService;
    }

    /// <summary>Listado de comunas de la región especificada.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<ComunaDto>>> Listar(
        [IdValido] int idRegion,
        CancellationToken cancellationToken) =>
        ToActionResult(await _comunaService.ListarPorRegionAsync(idRegion, cancellationToken));

    /// <summary>Información de una comuna de la región especificada.</summary>
    [HttpGet("{idComuna:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComunaDto>> Obtener(
        [IdValido] int idRegion,
        [IdValido] int idComuna,
        CancellationToken cancellationToken) =>
        ToActionResult(await _comunaService.ObtenerAsync(idRegion, idComuna, cancellationToken));

    /// <summary>Actualiza Superficie, Población y Densidad de la comuna indicada en el cuerpo.</summary>
    /// <remarks>La comuna debe pertenecer a la región de la ruta. Devuelve la comuna actualizada.</remarks>
    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ComunaDto>> Actualizar(
        [IdValido] int idRegion,
        [FromBody] ComunaActualizarDto datos,
        CancellationToken cancellationToken) =>
        ToActionResult(await _comunaService.ActualizarAsync(idRegion, datos, cancellationToken));
}
