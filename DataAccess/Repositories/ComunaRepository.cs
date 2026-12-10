using DataAccess.Entities;
using DataAccess.Sql;
using Microsoft.Data.SqlClient;

namespace DataAccess.Repositories;

internal sealed class ComunaRepository : IComunaRepository
{
    // Deben coincidir con DECIMAL(10, 2) de los parámetros de dbo.usp_Comuna_Actualizar.
    private const byte DecimalPrecision = 10;
    private const byte DecimalScale = 2;

    private readonly StoredProcedureExecutor _executor;

    public ComunaRepository(StoredProcedureExecutor executor)
    {
        _executor = executor;
    }

    public Task<IReadOnlyList<Comuna>> ListarPorRegionAsync(int idRegion, CancellationToken cancellationToken = default) =>
        _executor.QueryAsync(
            StoredProcedures.ComunaListarPorRegion,
            Map,
            cancellationToken,
            SqlParameters.Int("@IdRegion", idRegion));

    public async Task<Comuna?> ObtenerPorIdAsync(int idRegion, int idComuna, CancellationToken cancellationToken = default)
    {
        var comunas = await _executor.QueryAsync(
            StoredProcedures.ComunaObtenerPorId,
            Map,
            cancellationToken,
            SqlParameters.Int("@IdRegion", idRegion),
            SqlParameters.Int("@IdComuna", idComuna));

        return comunas.Count > 0 ? comunas[0] : null;
    }

    public async Task<ResultadoActualizacion> ActualizarAsync(ComunaActualizacion comuna, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(comuna);

        // SqlClient rechaza en el cliente (ArgumentException) un decimal que no cabe en
        // DECIMAL(10, 2). Se responde igual que el SP ante datos fuera de rango.
        if (!comuna.DecimalesEnRango)
        {
            return ResultadoActualizacion.DatosInvalidos;
        }

        var codigo = await _executor.ExecuteWithReturnValueAsync(
            StoredProcedures.ComunaActualizar,
            cancellationToken,
            SqlParameters.Int("@IdRegion", comuna.IdRegion),
            SqlParameters.Int("@IdComuna", comuna.IdComuna),
            SqlParameters.Decimal("@Superficie", comuna.Superficie, DecimalPrecision, DecimalScale),
            SqlParameters.Int("@Poblacion", comuna.Poblacion),
            SqlParameters.Decimal("@Densidad", comuna.Densidad, DecimalPrecision, DecimalScale));

        if (!Enum.IsDefined(typeof(ResultadoActualizacion), codigo))
        {
            throw new DataAccessException(
                StoredProcedures.ComunaActualizar,
                $"El procedimiento {StoredProcedures.ComunaActualizar} devolvió un código no reconocido: {codigo}.");
        }

        return (ResultadoActualizacion)codigo;
    }

    private static Comuna Map(SqlDataReader reader) => new(
        reader.GetInt32("IdComuna"),
        reader.GetNullableInt32("IdRegion"),
        reader.GetNullableString("Comuna"),
        reader.GetNullableDecimal("Superficie"),
        reader.GetNullableInt32("Poblacion"),
        reader.GetNullableDecimal("Densidad"));
}
