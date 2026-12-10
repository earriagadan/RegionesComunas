namespace DataAccess.Entities;

/// <summary>Datos que se envían a dbo.usp_Comuna_Actualizar.</summary>
public sealed record ComunaActualizacion(
    int IdRegion,
    int IdComuna,
    decimal Superficie,
    int Poblacion,
    decimal Densidad)
{
    /// <summary>Máximo representable por DECIMAL(10, 2), el tipo de Superficie y Densidad en SQL.</summary>
    public const decimal ValorDecimalMaximo = 99_999_999.99m;

    /// <summary>Indica si Superficie y Densidad caben en DECIMAL(10, 2).</summary>
    internal bool DecimalesEnRango =>
        Math.Abs(Superficie) <= ValorDecimalMaximo && Math.Abs(Densidad) <= ValorDecimalMaximo;
}
