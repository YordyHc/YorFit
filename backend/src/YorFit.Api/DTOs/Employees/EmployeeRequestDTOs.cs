using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Employees;

public sealed record CreateEmployeeDTO
{
    [Required]
    public Guid IdPersona { get; init; }

    [Required, MaxLength(100)]
    public required string Cargo { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Sueldo { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public required string Moneda { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }
}

public sealed record UpdateEmployeeDTO
{
    [Required, MaxLength(100)]
    public required string Cargo { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Sueldo { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public required string Moneda { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }
}
