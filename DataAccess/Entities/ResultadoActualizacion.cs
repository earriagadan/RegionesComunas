namespace DataAccess.Entities;

/// <summary>
/// Valores de retorno de dbo.usp_Comuna_Actualizar. Los números deben coincidir
/// con los definidos en Database/02_ProcedimientosAlmacenados.sql.
/// </summary>
public enum ResultadoActualizacion
{
    Actualizada = 0,
    RegionNoExiste = 1,
    ComunaNoExisteEnRegion = 2,
    DatosInvalidos = 3
}
