namespace API.Dtos;

/// <summary>Región.</summary>
/// <param name="IdRegion">Identificador de la región.</param>
/// <param name="Region">Nombre de la región.</param>
public sealed record RegionDto(int IdRegion, string? Region);
