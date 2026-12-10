using System.Data;
using Microsoft.Data.SqlClient;

namespace DataAccess.Sql;

/// <summary>
/// Fábrica de parámetros SQL con tipo, precisión y escala explícitos. Evita
/// AddWithValue, que infiere el tipo y puede provocar conversiones implícitas
/// y planes de ejecución distintos.
/// </summary>
internal static class SqlParameters
{
    public static SqlParameter Int(string name, int value) =>
        new(name, SqlDbType.Int) { Value = value };

    public static SqlParameter Decimal(string name, decimal value, byte precision, byte scale) =>
        new(name, SqlDbType.Decimal) { Precision = precision, Scale = scale, Value = value };
}
