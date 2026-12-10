using System.Data;
using Microsoft.Data.SqlClient;

namespace DataAccess.Sql;

/// <summary>
/// Único punto del proyecto que abre conexiones y ejecuta comandos. Solo admite
/// CommandType.StoredProcedure: no existe forma de enviar SQL de texto.
/// La conexión se abre y cierra por operación; el pool de ADO.NET la reutiliza.
/// </summary>
internal sealed class StoredProcedureExecutor
{
    private readonly string _connectionString;

    public StoredProcedureExecutor(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>Ejecuta un SP y mapea cada fila del resultado.</summary>
    public async Task<IReadOnlyList<T>> QueryAsync<T>(
        string storedProcedure,
        Func<SqlDataReader, T> map,
        CancellationToken cancellationToken,
        params SqlParameter[] parameters)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedure, parameters);

            await connection.OpenAsync(cancellationToken);
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var results = new List<T>();
            while (await reader.ReadAsync(cancellationToken))
            {
                results.Add(map(reader));
            }

            return results;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(storedProcedure, $"Error al ejecutar el procedimiento {storedProcedure}.", ex);
        }
    }

    /// <summary>Ejecuta un SP sin resultado tabular y devuelve su valor de RETURN.</summary>
    public async Task<int> ExecuteWithReturnValueAsync(
        string storedProcedure,
        CancellationToken cancellationToken,
        params SqlParameter[] parameters)
    {
        try
        {
            await using var connection = new SqlConnection(_connectionString);
            await using var command = CreateCommand(connection, storedProcedure, parameters);

            var returnValue = new SqlParameter("@ReturnValue", SqlDbType.Int)
            {
                Direction = ParameterDirection.ReturnValue
            };
            command.Parameters.Add(returnValue);

            await connection.OpenAsync(cancellationToken);
            await command.ExecuteNonQueryAsync(cancellationToken);

            return (int)returnValue.Value;
        }
        catch (SqlException ex)
        {
            throw new DataAccessException(storedProcedure, $"Error al ejecutar el procedimiento {storedProcedure}.", ex);
        }
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string storedProcedure, SqlParameter[] parameters)
    {
        var command = new SqlCommand(storedProcedure, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        command.Parameters.AddRange(parameters);
        return command;
    }
}
