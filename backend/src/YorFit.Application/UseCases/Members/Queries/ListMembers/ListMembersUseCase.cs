using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Members.Queries.ListMembers;

public sealed class ListMembersUseCase(IMemberRepository repository)
    : IRequestHandler<ListMembersQuery, PagedResult<ListMemberDTO>>
{
    public Task<PagedResult<ListMemberDTO>> Handle(ListMembersQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        return repository.ObtenerListadoPaginado(
            query.CodigoSocio,
            query.Estado,
            offset,
            query.TamanoPagina);
    }
}
