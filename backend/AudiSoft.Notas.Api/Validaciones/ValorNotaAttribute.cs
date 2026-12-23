using System.ComponentModel.DataAnnotations;
using AudiSoft.Notas.Api.Models;

namespace AudiSoft.Notas.Api.Validaciones;

/// <summary>Valida que la nota esté entre 0,0 y 5,0 y tenga máximo dos decimales.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ValorNotaAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext contexto)
    {
        // El valor ausente lo informa [Required].
        if (value is not decimal valor)
        {
            return ValidationResult.Success;
        }

        string[] campo = [contexto.MemberName ?? "Valor"];

        if (valor is < Nota.ValorMinimo or > Nota.ValorMaximo)
        {
            return new ValidationResult("El valor debe estar entre 0,0 y 5,0.", campo);
        }

        return decimal.Round(valor, 2) == valor
            ? ValidationResult.Success
            : new ValidationResult("El valor puede tener máximo dos decimales.", campo);
    }
}
