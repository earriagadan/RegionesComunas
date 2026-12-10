namespace API.Services;

public enum EstadoResultado
{
    Exito,
    NoEncontrado,
    DatosInvalidos
}

/// <summary>
/// Resultado de una operación de negocio. Permite que los servicios informen
/// "no encontrado" o "datos inválidos" sin conocer HTTP; el controller solo lo
/// traduce a un código de estado.
/// </summary>
public sealed record Resultado<T>(EstadoResultado Estado, T? Valor, string? Mensaje)
{
    public static Resultado<T> Exito(T valor) => new(EstadoResultado.Exito, valor, null);

    public static Resultado<T> NoEncontrado(string mensaje) => new(EstadoResultado.NoEncontrado, default, mensaje);

    public static Resultado<T> DatosInvalidos(string mensaje) => new(EstadoResultado.DatosInvalidos, default, mensaje);
}
