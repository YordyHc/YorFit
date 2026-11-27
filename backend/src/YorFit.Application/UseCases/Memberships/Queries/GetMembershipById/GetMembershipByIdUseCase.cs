using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Queries.GetMembershipById;

public sealed class GetMembershipByIdUseCase(IMembershipRepository repository)
    : IRequestHandler<GetMembershipByIdQuery, MembershipDto>
{
    public async Task<MembershipDto> Handle(GetMembershipByIdQuery query)
    {
        var membership = await repository.ObtenerPorId(query.Id)
            ?? throw new NotFoundException();

        return MembershipMapping.ToDto(membership);
    }
}
