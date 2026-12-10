using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace MVC.Models;

/// <summary>
/// Pantalla de edición. Las validaciones se ejecutan en el navegador (jQuery
/// Validation) y en el servidor; la API vuelve a validar porque no confía en el
/// cliente. La aplicación usa cultura invariante para leer números (punto
/// decimal), que es el formato que envía un input type="number".
/// </summary>
public sealed class ComunaEditarViewModel
{
    private const string Obligatorio = "El campo {0} es obligatorio.";
    private const string MaximoDosDecimales = "El campo {0} admite como máximo 2 decimales.";
    // Admite el signo para que un negativo muestre el mensaje de rango y no el de decimales.
    private const string PatronDosDecimales = @"^-?\d+(\.\d{1,2})?$";
    private const string ValorMaximo = "99999999.99"; // Límite de DECIMAL(10, 2) en la base de datos.

    // Identificadores: vienen de la ruta, no del formulario.
    [BindNever] public int IdRegion { get; set; }
    [BindNever] public int IdComuna { get; set; }

    // Solo lectura: se obtienen siempre desde la API, nunca desde lo que envía el navegador.
    [BindNever] public string? Region { get; set; }
    [BindNever] public string? Comuna { get; set; }

    [Display(Name = "Superficie (km²)")]
    [Required(ErrorMessage = Obligatorio)]
    [Range(typeof(decimal), "0.01", ValorMaximo,
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    [RegularExpression(PatronDosDecimales, ErrorMessage = MaximoDosDecimales)]
    public decimal? Superficie { get; set; }

    [Display(Name = "Población (habitantes)")]
    [Required(ErrorMessage = Obligatorio)]
    [Range(0, int.MaxValue, ErrorMessage = "El campo {0} debe ser mayor o igual a 0.")]
    public int? Poblacion { get; set; }

    [Display(Name = "Densidad (hab/km²)")]
    [Required(ErrorMessage = Obligatorio)]
    [Range(typeof(decimal), "0", ValorMaximo,
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "El campo {0} debe estar entre {1} y {2}.")]
    [RegularExpression(PatronDosDecimales, ErrorMessage = MaximoDosDecimales)]
    public decimal? Densidad { get; set; }

    public static ComunaEditarViewModel Desde(RegionModel region, ComunaModel comuna) => new()
    {
        IdRegion = region.IdRegion,
        IdComuna = comuna.IdComuna,
        Region = region.Region,
        Comuna = comuna.Comuna,
        Superficie = comuna.Superficie,
        Poblacion = comuna.Poblacion,
        Densidad = comuna.Densidad
    };

    public ComunaActualizarModel ToApiModel() =>
        new(IdComuna, Superficie!.Value, Poblacion!.Value, Densidad!.Value);
}
