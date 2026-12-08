using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Memberships.Queries.GetMemberMembershipHistory;

public sealed record GetMemberMembershipHistoryQuery(
    Guid IdSocio,
    string? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize)
    : IRequest<PagedResult<MembershipDto>>;
