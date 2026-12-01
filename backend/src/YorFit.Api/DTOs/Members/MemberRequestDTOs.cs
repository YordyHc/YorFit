using System.ComponentModel.DataAnnotations;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Api.DTOs.Members;

public sealed record CreateMemberDTO
{
    [Required]
    public required CreateMemberPersonaDTO Persona { get; init; }

    [Required]
    public required CreateMemberUserDTO Usuario { get; init; }

    [Required, MaxLength(30)]
    public required string CodigoSocio { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }

    [Required]
    public Guid IdPlan { get; init; }

    public List<Guid>? IdPromociones { get; init; }
}

public sealed record CreateMemberPersonaDTO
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

public sealed record CreateMemberUserDTO
{
    [Required]
    public Guid IdSede { get; init; }

    [Required, MaxLength(50)]
    public required string NombreUsuario { get; init; }

    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    [Required, MinLength(12), MaxLength(128)]
    public required string Password { get; init; }

    public bool RequiereCambioPassword { get; init; }
}

public sealed record UpdateMemberDTO
{
    [Required, MaxLength(30)]
    public required string CodigoSocio { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }
}
