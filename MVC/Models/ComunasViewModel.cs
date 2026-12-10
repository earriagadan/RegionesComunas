namespace MVC.Models;

/// <summary>Pantalla de comunas de una región.</summary>
public sealed record ComunasViewModel(RegionModel Region, IReadOnlyList<ComunaModel> Comunas);
