using Microsoft.AspNetCore.Mvc;
using MVC.Services;

namespace MVC.Controllers;

/// <summary>Pantalla 1: listado de regiones.</summary>
public sealed class RegionesController : Controller
{
    private readonly IRegionesApiClient _api;

    public RegionesController(IRegionesApiClient api)
    {
        _api = api;
    }

    [HttpGet("")]
    [HttpGet("regiones")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        View(await _api.ListarRegionesAsync(cancellationToken));
}
