using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Promotions.Queries.FilterPromotions;

public sealed record FilterPromotionsQuery(
    Guid? IdSede,
    string? Nombre,
    string? Estado,
    DateOnly? VigenteEn,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize)
    : IRequest<PagedResult<PromotionDto>>;
