using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;

public sealed record FilterMembershipPlansQuery(
    Guid? IdSede,
    string? Nombre,
    string? Estado) : IRequest<List<MembershipPlanDto>>;
