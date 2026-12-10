using System.Globalization;

namespace MVC.Models;

/// <summary>Formato chileno para mostrar números en las vistas (solo presentación).</summary>
public static class Formato
{
    private static readonly CultureInfo Chile = CultureInfo.GetCultureInfo("es-CL");

    public static string Decimal(decimal? valor) => valor?.ToString("N2", Chile) ?? "—";

    public static string Entero(int? valor) => valor?.ToString("N0", Chile) ?? "—";
}
