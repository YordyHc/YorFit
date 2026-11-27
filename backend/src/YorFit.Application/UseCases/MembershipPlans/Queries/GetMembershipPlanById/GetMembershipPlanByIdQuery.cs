using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.GetMembershipPlanById;

public sealed record GetMembershipPlanByIdQuery(Guid Id) : IRequest<MembershipPlanDto>;
