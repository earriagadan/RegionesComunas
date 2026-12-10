using DataAccess.Entities;
using DataAccess.Sql;
using Microsoft.Data.SqlClient;

namespace DataAccess.Repositories;

internal sealed class RegionRepository : IRegionRepository
{
    private readonly StoredProcedureExecutor _executor;

    public RegionRepository(StoredProcedureExecutor executor)
    {
        _executor = executor;
    }

    public Task<IReadOnlyList<Region>> ListarAsync(CancellationToken cancellationToken = default) =>
        _executor.QueryAsync(StoredProcedures.RegionListar, Map, cancellationToken);

    public async Task<Region?> ObtenerPorIdAsync(int idRegion, CancellationToken cancellationToken = default)
    {
        var regiones = await _executor.QueryAsync(
            StoredProcedures.RegionObtenerPorId,
            Map,
            cancellationToken,
            SqlParameters.Int("@IdRegion", idRegion));

        return regiones.Count > 0 ? regiones[0] : null;
    }

    private static Region Map(SqlDataReader reader) => new(
        reader.GetInt32("IdRegion"),
        reader.GetNullableString("Region"));
}
