using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Commands.CreatePromotion;

public sealed record CreatePromotionCommand(
    Guid IdSede,
    string Nombre,
    string TipoDescuento,
    decimal ValorDescuento,
    string? MonedaDescuento,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    Guid CreadoPor,
    IReadOnlyCollection<Guid>? IdPlanes) : IRequest<Guid>;
