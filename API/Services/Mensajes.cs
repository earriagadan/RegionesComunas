namespace API.Services;

/// <summary>Mensajes de negocio compartidos por los servicios.</summary>
internal static class Mensajes
{
    public static string RegionNoExiste(int idRegion) =>
        $"No existe la región {idRegion}.";

    public static string ComunaNoExisteEnRegion(int idRegion, int idComuna) =>
        $"No existe la comuna {idComuna} en la región {idRegion}.";
}
