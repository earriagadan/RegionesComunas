namespace DataAccess.Entities;

/// <summary>Fila de la tabla dbo.Region.</summary>
/// <param name="IdRegion">Identificador de la región.</param>
/// <param name="Nombre">Columna "Region" (renombrada: C# no permite un miembro con el nombre del tipo).</param>
public sealed record Region(int IdRegion, string? Nombre);
