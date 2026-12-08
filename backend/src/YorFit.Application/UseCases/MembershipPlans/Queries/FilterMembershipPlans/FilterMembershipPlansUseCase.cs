using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;

public sealed class FilterMembershipPlansUseCase(IMembershipPlanRepository repository)
    : IRequestHandler<FilterMembershipPlansQuery, PagedResult<MembershipPlanDto>>
{
    public async Task<PagedResult<MembershipPlanDto>> Handle(FilterMembershipPlansQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        var plans = await repository.ObtenerFiltradoPaginado(
            query.IdSede,
            query.Nombre,
            query.Estado,
            offset,
            query.TamanoPagina);
        return plans.Map(MembershipPlanMapping.ToDto);
    }
}
