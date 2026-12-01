using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Members;

public sealed record CreateMemberDTO
{
    [Required]
    public Guid IdPersona { get; init; }

    [Required, MaxLength(30)]
    public required string CodigoSocio { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }

    [Required]
    public Guid IdPlan { get; init; }

    [Required]
    public DateOnly FechaInicio { get; init; }

    public List<Guid>? IdPromociones { get; init; }
}

public sealed record UpdateMemberDTO
{
    [Required, MaxLength(30)]
    public required string CodigoSocio { get; init; }

    [Required]
    public DateOnly FechaIngreso { get; init; }
}
