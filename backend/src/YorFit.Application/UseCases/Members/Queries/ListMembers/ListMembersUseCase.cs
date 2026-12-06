using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Members.Queries.ListMembers;

public sealed class ListMembersUseCase(IMemberRepository repository)
    : IRequestHandler<ListMembersQuery, List<ListMemberDTO>>
{
    public Task<List<ListMemberDTO>> Handle(ListMembersQuery query) =>
        repository.ObtenerListado(query.CodigoSocio, query.Estado);
}
