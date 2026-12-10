using System.ComponentModel.DataAnnotations;
using API.Validation;
using DataAccess.Entities;

namespace API.Dtos;

/// <summary>
/// Cuerpo de POST /region/{idRegion}/comuna. La región viene en la ruta; la
/// comuna a actualizar, en el cuerpo.
/// Las propiedades son nulables para que [Required] detecte campos ausentes en
/// el JSON (un decimal no nulable tomaría 0 sin avisar).
/// </summary>
public sealed class ComunaActualizarDto
{
    private const string Obligatorio = "El campo {0} es obligatorio.";

    /// <summary>Identificador de la comuna a actualizar.</summary>
    [Required(ErrorMessage = Obligatorio)]
    [IdValido]
    public int? IdComuna { get; init; }

    /// <summary>Superficie en km² (mayor que 0, máximo 2 decimales).</summary>
    [Required(ErrorMessage = Obligatorio)]
    [DecimalSql(EstrictamentePositivo = true)]
    public decimal? Superficie { get; init; }

    /// <summary>Número de habitantes (0 o más).</summary>
    [Required(ErrorMessage = Obligatorio)]
    [Range(0, int.MaxValue, ErrorMessage = "El campo {0} debe ser mayor o igual a 0.")]
    public int? Poblacion { get; init; }

    /// <summary>Habitantes por km² (0 o más, máximo 2 decimales).</summary>
    [Required(ErrorMessage = Obligatorio)]
    [DecimalSql]
    public decimal? Densidad { get; init; }

    /// <summary>Convierte el DTO (ya validado) en la entidad de DataAccess.</summary>
    public ComunaActualizacion ToEntity(int idRegion) =>
        new(idRegion, IdComuna!.Value, Superficie!.Value, Poblacion!.Value, Densidad!.Value);
}
