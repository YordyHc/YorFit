using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Members;

public sealed record CreateMemberDTO
{
    [Required]
    public Guid IdPersona { get; init; }

    [Required, MaxLength(30)]
    public required string CodigoSocio { get; init; }

    [Required]
    public DateTime FechaIngreso { get; init; }
}

public sealed record UpdateMemberDTO
{
    [Required, MaxLength(30)]
    public required string CodigoSocio { get; init; }

    [Required]
    public DateTime FechaIngreso { get; init; }
}
