using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Queries.GetMemberMembershipHistory;

public sealed record GetMemberMembershipHistoryQuery(Guid IdSocio, string? Estado)
    : IRequest<List<MembershipDto>>;
