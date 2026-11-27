using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Commands.CancelMembership;

public sealed record CancelMembershipCommand(Guid Id) : IRequest;
