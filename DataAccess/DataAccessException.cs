namespace DataAccess;

/// <summary>
/// Error al ejecutar un procedimiento almacenado. Envuelve la SqlException
/// original y agrega el nombre del procedimiento como contexto, sin exponer
/// detalles de la conexión.
/// </summary>
public sealed class DataAccessException : Exception
{
    public string StoredProcedure { get; }

    public DataAccessException(string storedProcedure, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        StoredProcedure = storedProcedure;
    }
}
