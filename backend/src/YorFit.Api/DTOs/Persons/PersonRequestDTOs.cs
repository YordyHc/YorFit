using System.ComponentModel.DataAnnotations;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Api.DTOs.Persons;

public sealed record CreatePersonDTO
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

public sealed record UpdatePersonDTO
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
