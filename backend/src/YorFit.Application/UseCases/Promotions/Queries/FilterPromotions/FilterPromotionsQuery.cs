using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Queries.FilterPromotions;

public sealed record FilterPromotionsQuery(
    Guid? IdSede,
    string? Nombre,
    string? Estado,
    DateOnly? VigenteEn) : IRequest<List<PromotionDto>>;
