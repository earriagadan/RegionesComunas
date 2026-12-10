namespace MVC.Models;

/// <summary>Comuna tal como la entrega la API.</summary>
public sealed record ComunaModel(
    int IdComuna,
    int? IdRegion,
    string? Comuna,
    decimal? Superficie,
    int? Poblacion,
    decimal? Densidad);
