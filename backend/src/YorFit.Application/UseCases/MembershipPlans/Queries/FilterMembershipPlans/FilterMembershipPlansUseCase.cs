using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;

public sealed class FilterMembershipPlansUseCase(IMembershipPlanRepository repository)
    : IRequestHandler<FilterMembershipPlansQuery, List<MembershipPlanDto>>
{
    public async Task<List<MembershipPlanDto>> Handle(FilterMembershipPlansQuery query)
    {
        var plans = await repository.ObtenerFiltrado(query.IdSede, query.Nombre, query.Estado);
        return plans.Select(MembershipPlanMapping.ToDto).ToList();
    }
}
