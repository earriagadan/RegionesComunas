using API.Dtos;
using API.Services;
using API.Validation;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Route("region")]
public sealed class RegionController : ApiControllerBase
{
    private readonly IRegionService _regionService;

    public RegionController(IRegionService regionService)
    {
        _regionService = regionService;
    }

    /// <summary>Listado de regiones.</summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RegionDto>>> Listar(CancellationToken cancellationToken) =>
        Ok(await _regionService.ListarAsync(cancellationToken));

    /// <summary>Información de una región.</summary>
    [HttpGet("{idRegion:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegionDto>> Obtener(
        [IdValido] int idRegion,
        CancellationToken cancellationToken) =>
        ToActionResult(await _regionService.ObtenerAsync(idRegion, cancellationToken));
}
