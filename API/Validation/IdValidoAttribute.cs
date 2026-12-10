using System.ComponentModel.DataAnnotations;

namespace API.Validation;

/// <summary>Identificador positivo (columnas IDENTITY que comienzan en 1).</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class IdValidoAttribute : RangeAttribute
{
    public IdValidoAttribute() : base(1, int.MaxValue)
    {
        ErrorMessage = "El campo {0} debe ser mayor que 0.";
    }
}
