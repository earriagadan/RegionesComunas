using MVC.Models;

namespace MVC.Services;

/// <summary>
/// Resultado del POST de actualización. Los rechazos esperables (400 y 404) se
/// devuelven como datos para mostrarlos en el formulario; no son excepciones.
/// </summary>
public sealed record ResultadoGuardado(
    bool Exito,
    ComunaModel? Comuna,
    string? Mensaje,
    IReadOnlyDictionary<string, string[]> Errores)
{
    private static readonly IReadOnlyDictionary<string, string[]> SinErrores = new Dictionary<string, string[]>();

    public static ResultadoGuardado Correcto(ComunaModel comuna) => new(true, comuna, null, SinErrores);

    public static ResultadoGuardado Rechazado(string? mensaje, IReadOnlyDictionary<string, string[]>? errores = null) =>
        new(false, null, mensaje, errores ?? SinErrores);
}
