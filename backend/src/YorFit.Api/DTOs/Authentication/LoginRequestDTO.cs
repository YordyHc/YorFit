using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Authentication;

public sealed record LoginRequestDTO
{
    [Required, EmailAddress, MaxLength(254)]
    public required string Email { get; init; }

    [Required, MaxLength(128)]
    public required string Password { get; init; }
}
