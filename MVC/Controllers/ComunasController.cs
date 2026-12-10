using Microsoft.AspNetCore.Mvc;
using MVC.Models;
using MVC.Services;

namespace MVC.Controllers;

/// <summary>Pantallas 2 y 3: comunas de una región y edición de una comuna.</summary>
[Route("regiones/{idRegion:int}/comunas")]
public sealed class ComunasController : Controller
{
    private readonly IRegionesApiClient _api;

    public ComunasController(IRegionesApiClient api)
    {
        _api = api;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int idRegion, CancellationToken cancellationToken)
    {
        // Las dos llamadas son independientes: se ejecutan en paralelo.
        var regionTask = _api.ObtenerRegionAsync(idRegion, cancellationToken);
        var comunasTask = _api.ListarComunasAsync(idRegion, cancellationToken);
        await Task.WhenAll(regionTask, comunasTask);

        if (regionTask.Result is not { } region || comunasTask.Result is not { } comunas)
            return VolverARegiones($"La región {idRegion} no existe.");

        return View(new ComunasViewModel(region, comunas));
    }

    [HttpGet("{idComuna:int}/editar")]
    public async Task<IActionResult> Editar(int idRegion, int idComuna, CancellationToken cancellationToken)
    {
        var modelo = new ComunaEditarViewModel { IdRegion = idRegion, IdComuna = idComuna };
        if (!await CargarDatosAsync(modelo, sobrescribirValores: true, cancellationToken))
            return VolverARegiones($"La comuna {idComuna} no existe en la región {idRegion}.");

        return View(modelo);
    }

    // El token antiforgery se valida globalmente (AutoValidateAntiforgeryToken en Program.cs).
    [HttpPost("{idComuna:int}/editar")]
    public async Task<IActionResult> Editar(int idRegion, int idComuna, ComunaEditarViewModel modelo, CancellationToken cancellationToken)
    {
        modelo.IdRegion = idRegion;
        modelo.IdComuna = idComuna;

        if (ModelState.IsValid)
        {
            var resultado = await _api.ActualizarComunaAsync(idRegion, modelo.ToApiModel(), cancellationToken);
            if (resultado.Exito)
            {
                // Post/Redirect/Get: evita reenviar el formulario al recargar la página.
                TempData[Alertas.Exito] = $"Los datos de la comuna {resultado.Comuna?.Comuna} se guardaron correctamente.";
                return RedirectToAction(nameof(Editar), new { idRegion, idComuna });
            }

            AgregarErrores(resultado);
        }

        // Se vuelve a mostrar el formulario con lo que escribió el usuario y los errores.
        if (!await CargarDatosAsync(modelo, sobrescribirValores: false, cancellationToken))
            return VolverARegiones($"La comuna {idComuna} no existe en la región {idRegion}.");

        return View(modelo);
    }

    /// <summary>Obtiene desde la API los nombres de región y comuna (y, si se pide, los valores actuales).</summary>
    private async Task<bool> CargarDatosAsync(ComunaEditarViewModel modelo, bool sobrescribirValores, CancellationToken cancellationToken)
    {
        var regionTask = _api.ObtenerRegionAsync(modelo.IdRegion, cancellationToken);
        var comunaTask = _api.ObtenerComunaAsync(modelo.IdRegion, modelo.IdComuna, cancellationToken);
        await Task.WhenAll(regionTask, comunaTask);

        if (regionTask.Result is not { } region || comunaTask.Result is not { } comuna)
            return false;

        modelo.Region = region.Region;
        modelo.Comuna = comuna.Comuna;

        if (sobrescribirValores)
        {
            modelo.Superficie = comuna.Superficie;
            modelo.Poblacion = comuna.Poblacion;
            modelo.Densidad = comuna.Densidad;
        }

        return true;
    }

    /// <summary>Traslada al formulario los errores devueltos por la API.</summary>
    private void AgregarErrores(ResultadoGuardado resultado)
    {
        foreach (var (campo, mensajes) in resultado.Errores)
        {
            foreach (var mensaje in mensajes)
                ModelState.AddModelError(campo, mensaje);
        }

        if (resultado.Errores.Count == 0)
            ModelState.AddModelError(string.Empty, resultado.Mensaje ?? "No fue posible guardar los datos.");
    }

    private RedirectToActionResult VolverARegiones(string mensaje)
    {
        TempData[Alertas.Error] = mensaje;
        return RedirectToAction(nameof(RegionesController.Index), "Regiones");
    }
}
