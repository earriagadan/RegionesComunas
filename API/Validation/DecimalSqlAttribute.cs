using System.ComponentModel.DataAnnotations;
using DataAccess.Entities;

namespace API.Validation;

/// <summary>
/// Valida que un decimal sea representable en DECIMAL(10, 2): como máximo
/// <see cref="ComunaActualizacion.ValorDecimalMaximo"/> y 2 decimales. Reutiliza el
/// límite definido en DataAccess para no duplicarlo. Los nulos se dejan a [Required].
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class DecimalSqlAttribute : ValidationAttribute
{
    private const int DecimalesPermitidos = 2;

    /// <summary>Si es true, el valor debe ser mayor que 0; si no, mayor o igual a 0.</summary>
    public bool EstrictamentePositivo { get; init; }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not decimal valor)
            return ValidationResult.Success;

        var minimoValido = EstrictamentePositivo ? valor > 0 : valor >= 0;
        if (!minimoValido || valor > ComunaActualizacion.ValorDecimalMaximo)
        {
            var minimo = EstrictamentePositivo ? "mayor que 0" : "mayor o igual a 0";
            return Error(validationContext, $"debe ser {minimo} y menor o igual a {ComunaActualizacion.ValorDecimalMaximo}.");
        }

        if (decimal.Round(valor, DecimalesPermitidos) != valor)
            return Error(validationContext, $"admite como máximo {DecimalesPermitidos} decimales.");

        return ValidationResult.Success;
    }

    private static ValidationResult Error(ValidationContext context, string mensaje) =>
        new($"El campo {context.DisplayName} {mensaje}",
            context.MemberName is null ? null : new[] { context.MemberName });
}
