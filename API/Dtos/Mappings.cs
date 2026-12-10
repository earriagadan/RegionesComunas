using DataAccess.Entities;

namespace API.Dtos;

/// <summary>Conversión de entidades de DataAccess a DTOs de la API.</summary>
internal static class Mappings
{
    public static RegionDto ToDto(this Region region) =>
        new(region.IdRegion, region.Nombre);

    public static ComunaDto ToDto(this Comuna comuna) =>
        new(comuna.IdComuna, comuna.IdRegion, comuna.Nombre, comuna.Superficie, comuna.Poblacion, comuna.Densidad);
}
