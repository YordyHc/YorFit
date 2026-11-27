using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Commands.ActivateMembership;

public sealed record ActivateMembershipCommand(Guid Id) : IRequest;
