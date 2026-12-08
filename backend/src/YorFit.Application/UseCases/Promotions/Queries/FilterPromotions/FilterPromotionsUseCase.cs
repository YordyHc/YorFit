using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Promotions.Queries.FilterPromotions;

public sealed class FilterPromotionsUseCase(IPromotionRepository repository)
    : IRequestHandler<FilterPromotionsQuery, PagedResult<PromotionDto>>
{
    public async Task<PagedResult<PromotionDto>> Handle(FilterPromotionsQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        var promotions = await repository.ObtenerFiltradoPaginado(
            query.IdSede,
            query.Nombre,
            query.Estado,
            query.VigenteEn,
            offset,
            query.TamanoPagina);

        return promotions.Map(PromotionMapping.ToDto);
    }
}
