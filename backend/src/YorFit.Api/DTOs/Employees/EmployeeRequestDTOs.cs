using System.ComponentModel.DataAnnotations;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Api.DTOs.Employees;

public sealed record CreateEmployeeDTO
{
    [Required]
    public required CreateEmployeePersonDTO Persona { get; init; }

    [Required, MaxLength(100)]
    public required string Cargo { get; init; }

    [Range(0, double.MaxValue)]
    public decimal Sueldo { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public required string Moneda { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }

    [Required]
    public required CreateEmployeeUserDTO Usuario { get; init; }
}

public sealed record CreateEmployeePersonDTO
{
    [Required, MaxLength(100)]
    public required string Nombres { get; init; }

    [Required, MaxLength(100)]
    public required string Apellidos { get; init; }

    [Required]
    public IdentityDocumentType TipoDocumento { get; init; }

    [Required, MaxLength(30)]
    public required string NumeroDocumento { get; init; }

    [Required]
    public required string CodigoPais { get; init; }

    [Required]
    public required string NumeroNacional { get; init; }

    [Required]
    public required string LineaDireccion1 { get; init; }

    public string? LineaDireccion2 { get; init; }

    [Required]
    public required string Distrito { get; init; }

    [Required]
    public required string Provincia { get; init; }

    public string? Referencia { get; init; }

    [Required]
    public required string Pais { get; init; }

    [Required]
    public DateOnly FechaNacimiento { get; init; }
}

public sealed record CreateEmployeeUserDTO
{
    [Required]
    public Guid IdSede { get; init; }

    [Required]
    public Guid IdRol { get; init; }

    [Required, MaxLength(50)]
    public required string NombreUsuario { get; init; }

    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    [Required, MinLength(12), MaxLength(128)]
    public required string Password { get; init; }

    public bool RequiereCambioPassword { get; init; }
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
