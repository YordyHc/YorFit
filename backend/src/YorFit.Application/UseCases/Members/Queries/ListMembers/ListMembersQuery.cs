using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Members.Queries.ListMembers;

public record ListMembersQuery(
    string? CodigoSocio,
    bool? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize
) : IRequest<PagedResult<ListMemberDTO>>;
