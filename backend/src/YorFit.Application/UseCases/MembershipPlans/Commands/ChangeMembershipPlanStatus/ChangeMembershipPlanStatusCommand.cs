using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Commands.ChangeMembershipPlanStatus;

public sealed record ChangeMembershipPlanStatusCommand(Guid Id, bool Activo) : IRequest;
