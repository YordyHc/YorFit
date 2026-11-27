using System.ComponentModel.DataAnnotations;

namespace YorFit.Api.DTOs.Promotions;

public sealed record CreatePromotionDTO
{
    [Required]
    public Guid IdSede { get; init; }

    [Required, MaxLength(100)]
    public required string Nombre { get; init; }

    [Required, MaxLength(15)]
    public required string TipoDescuento { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal ValorDescuento { get; init; }

    [StringLength(3, MinimumLength = 3)]
    public string? MonedaDescuento { get; init; }

    [Required]
    public DateOnly FechaInicio { get; init; }

    [Required]
    public DateOnly FechaFin { get; init; }

    [Required]
    public Guid CreadoPor { get; init; }

    [Required, MinLength(1)]
    public required List<Guid> IdPlanes { get; init; }
}

public sealed record UpdatePromotionDTO
{
    [Required, MaxLength(100)]
    public required string Nombre { get; init; }

    [Required, MaxLength(15)]
    public required string TipoDescuento { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999.99")]
    public decimal ValorDescuento { get; init; }

    [StringLength(3, MinimumLength = 3)]
    public string? MonedaDescuento { get; init; }

    [Required]
    public DateOnly FechaInicio { get; init; }

    [Required]
    public DateOnly FechaFin { get; init; }

    [Required, MinLength(1)]
    public required List<Guid> IdPlanes { get; init; }
}

public sealed record ChangePromotionStatusDTO
{
    [Required]
    public bool? Activo { get; init; }
}
