using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.MembershipPlans;

public sealed record CreateMembershipPlanDTO
{
    [Required]
    public Guid IdSede { get; init; }

    [Required, MaxLength(100)]
    public required string Nombre { get; init; }

    [Range(1, int.MaxValue)]
    public int DuracionValor { get; init; }

    [Required, MaxLength(10)]
    public required string UnidadDuracion { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal Precio { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public required string Moneda { get; init; }
}

public sealed record UpdateMembershipPlanDTO
{
    [Required, MaxLength(100)]
    public required string Nombre { get; init; }

    [Range(1, int.MaxValue)]
    public int DuracionValor { get; init; }

    [Required, MaxLength(10)]
    public required string UnidadDuracion { get; init; }

    [Range(typeof(decimal), "0", "9999999999.99")]
    public decimal Precio { get; init; }

    [Required, StringLength(3, MinimumLength = 3)]
    public required string Moneda { get; init; }
}

public sealed record ChangeMembershipPlanStatusDTO
{
    [Required]
    public bool? Activo { get; init; }
}
