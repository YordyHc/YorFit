using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Queries.GetMembershipById;

public sealed record GetMembershipByIdQuery(Guid Id) : IRequest<MembershipDto>;
