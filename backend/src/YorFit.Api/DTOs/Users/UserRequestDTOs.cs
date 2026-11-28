using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Users;

public sealed record CreateUserDTO
{
    [Required]
    public Guid IdPersona { get; init; }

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

public sealed record UpdateUserDTO
{
    [Required]
    public Guid IdSede { get; init; }

    [Required]
    public Guid IdRol { get; init; }

    [Required, MaxLength(50)]
    public required string NombreUsuario { get; init; }

    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }
}
