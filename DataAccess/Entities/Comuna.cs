namespace DataAccess.Entities;

/// <summary>
/// Comuna con su InformacionAdicional ya interpretada. El XML se lee en la vista
/// dbo.vw_ComunaDetalle, por lo que aquí llegan valores tipados. Son nulables
/// porque las columnas del modelo lo son y el XML podría venir vacío o incompleto.
/// </summary>
public sealed record Comuna(
    int IdComuna,
    int? IdRegion,
    string? Nombre,
    decimal? Superficie,
    int? Poblacion,
    decimal? Densidad);
