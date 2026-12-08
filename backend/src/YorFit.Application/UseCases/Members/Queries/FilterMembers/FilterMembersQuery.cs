using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Members.Queries.FilterMembers;

public record FilterMembersQuery(
    string? CodigoSocio,
    Guid? IdPersona,
    bool? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize
) : IRequest<PagedResult<FilteredMemberDTO>>;
