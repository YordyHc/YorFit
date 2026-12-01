using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Contracts;

namespace YorFit.Application.UseCases.Memberships.Commands.CreateMembership;

public sealed class CreateMembershipUseCase(
    IMemberRepository memberRepository,
    IMembershipRepository membershipRepository,
    MembershipBuilder membershipBuilder) : IRequestHandler<CreateMembershipCommand, Guid>
{
    public async Task<Guid> Handle(CreateMembershipCommand command)
    {
        var member = await memberRepository.ObtenerPorId(command.IdSocio)
            ?? throw new NotFoundException();
        var (membership, promotions) = await membershipBuilder.Crear(
            member,
            command.IdPlan,
            command.IdMembresiaAnterior,
            command.FechaInicio,
            command.IdPromociones);
        await membershipRepository.Agregar(membership, promotions);
        return membership.Id;
    }
}
