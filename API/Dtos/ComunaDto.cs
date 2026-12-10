namespace API.Dtos;

/// <summary>Comuna con su información adicional (Superficie, Población y Densidad).</summary>
/// <param name="IdComuna">Identificador de la comuna.</param>
/// <param name="IdRegion">Región a la que pertenece.</param>
/// <param name="Comuna">Nombre de la comuna.</param>
/// <param name="Superficie">Superficie en km².</param>
/// <param name="Poblacion">Número de habitantes.</param>
/// <param name="Densidad">Habitantes por km².</param>
public sealed record ComunaDto(
    int IdComuna,
    int? IdRegion,
    string? Comuna,
    decimal? Superficie,
    int? Poblacion,
    decimal? Densidad);
