using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Members.Queries.ListMembers;

public record ListMembersQuery(
    string? CodigoSocio,
    bool? Estado
) : IRequest<List<ListMemberDTO>>;
