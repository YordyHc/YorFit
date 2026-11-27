using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Queries.GetMemberMembershipHistory;

public sealed class GetMemberMembershipHistoryUseCase(
    IMemberRepository memberRepository,
    IMembershipRepository membershipRepository)
    : IRequestHandler<GetMemberMembershipHistoryQuery, List<MembershipDto>>
{
    public async Task<List<MembershipDto>> Handle(GetMemberMembershipHistoryQuery query)
    {
        if (await memberRepository.ObtenerPorId(query.IdSocio) is null)
            throw new NotFoundException();

        var history = await membershipRepository.ObtenerHistorial(query.IdSocio, query.Estado);
        return history.Select(MembershipMapping.ToDto).ToList();
    }
}
