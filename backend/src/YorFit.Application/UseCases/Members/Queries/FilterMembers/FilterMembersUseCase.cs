using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Members.Queries.FilterMembers;

public class FilterMembersUseCase(IMemberRepository repository)
    : IRequestHandler<FilterMembersQuery, PagedResult<FilteredMemberDTO>>
{
    public async Task<PagedResult<FilteredMemberDTO>> Handle(FilterMembersQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        var members = await repository.ObtenerFiltradoPaginado(
            query.CodigoSocio,
            query.IdPersona,
            query.Estado,
            offset,
            query.TamanoPagina);

        return members.Map(member => new FilteredMemberDTO(
            member.Id,
            member.IdPersona,
            member.CodigoSocio,
            member.FechaIngreso,
            member.Estado));
    }
}
