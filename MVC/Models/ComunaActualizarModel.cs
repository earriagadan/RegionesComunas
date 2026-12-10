namespace MVC.Models;

/// <summary>Cuerpo JSON del POST /region/{idRegion}/comuna de la API.</summary>
public sealed record ComunaActualizarModel(int IdComuna, decimal Superficie, int Poblacion, decimal Densidad);
