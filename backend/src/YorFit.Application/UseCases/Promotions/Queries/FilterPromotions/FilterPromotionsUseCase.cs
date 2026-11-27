using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Promotions.Queries.FilterPromotions;

public sealed class FilterPromotionsUseCase(IPromotionRepository repository)
    : IRequestHandler<FilterPromotionsQuery, List<PromotionDto>>
{
    public async Task<List<PromotionDto>> Handle(FilterPromotionsQuery query)
    {
        var promotions = await repository.ObtenerFiltrado(
            query.IdSede,
            query.Nombre,
            query.Estado,
            query.VigenteEn);

        return promotions.Select(PromotionMapping.ToDto).ToList();
    }
}
