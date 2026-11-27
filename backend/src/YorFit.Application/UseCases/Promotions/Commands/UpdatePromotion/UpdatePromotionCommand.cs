using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Commands.UpdatePromotion;

public sealed record UpdatePromotionCommand(
    Guid Id,
    string Nombre,
    string TipoDescuento,
    decimal ValorDescuento,
    string? MonedaDescuento,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    IReadOnlyCollection<Guid>? IdPlanes) : IRequest;
