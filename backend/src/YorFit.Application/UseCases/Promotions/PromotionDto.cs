namespace YorFit.Application.UseCases.Promotions;

public sealed record PromotionDto(
    Guid Id,
    Guid IdSede,
    string Nombre,
    string TipoDescuento,
    decimal ValorDescuento,
    string? MonedaDescuento,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string Estado,
    Guid CreadoPor,
    IReadOnlyList<Guid> IdPlanes);
