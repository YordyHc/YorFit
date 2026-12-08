using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;

public sealed record FilterMembershipPlansQuery(
    Guid? IdSede,
    string? Nombre,
    string? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize)
    : IRequest<PagedResult<MembershipPlanDto>>;
