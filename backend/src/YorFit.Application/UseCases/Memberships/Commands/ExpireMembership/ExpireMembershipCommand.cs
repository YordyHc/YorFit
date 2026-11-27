using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Commands.ExpireMembership;

public sealed record ExpireMembershipCommand(Guid Id) : IRequest;
