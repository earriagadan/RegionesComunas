namespace DataAccess.Sql;

/// <summary>Nombres de los procedimientos almacenados (Database/02_ProcedimientosAlmacenados.sql).</summary>
internal static class StoredProcedures
{
    public const string RegionListar = "dbo.usp_Region_Listar";
    public const string RegionObtenerPorId = "dbo.usp_Region_ObtenerPorId";
    public const string ComunaListarPorRegion = "dbo.usp_Comuna_ListarPorRegion";
    public const string ComunaObtenerPorId = "dbo.usp_Comuna_ObtenerPorId";
    public const string ComunaActualizar = "dbo.usp_Comuna_Actualizar";
}
