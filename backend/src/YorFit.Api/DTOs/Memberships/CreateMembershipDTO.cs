using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Memberships;

public sealed record CreateMembershipDTO
{
    [Required]
    public Guid IdSocio { get; init; }

    [Required]
    public Guid IdPlan { get; init; }

    public Guid? IdMembresiaAnterior { get; init; }

    [Required]
    public DateOnly FechaInicio { get; init; }

    public List<Guid>? IdPromociones { get; init; }
}
