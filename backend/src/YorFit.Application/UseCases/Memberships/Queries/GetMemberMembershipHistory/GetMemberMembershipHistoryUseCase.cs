using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Memberships.Queries.GetMemberMembershipHistory;

public sealed class GetMemberMembershipHistoryUseCase(
    IMemberRepository memberRepository,
    IMembershipRepository membershipRepository)
    : IRequestHandler<GetMemberMembershipHistoryQuery, PagedResult<MembershipDto>>
{
    public async Task<PagedResult<MembershipDto>> Handle(GetMemberMembershipHistoryQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        if (await memberRepository.ObtenerPorId(query.IdSocio) is null)
            throw new NotFoundException();

        var history = await membershipRepository.ObtenerHistorialPaginado(
            query.IdSocio,
            query.Estado,
            offset,
            query.TamanoPagina);
        return history.Map(MembershipMapping.ToDto);
    }
}
