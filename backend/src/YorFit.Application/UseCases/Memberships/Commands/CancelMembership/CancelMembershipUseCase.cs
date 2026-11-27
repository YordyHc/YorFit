using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Commands.CancelMembership;

public sealed class CancelMembershipUseCase(IMembershipRepository repository)
    : IRequestHandler<CancelMembershipCommand>
{
    public async Task Handle(CancelMembershipCommand command)
    {
        var membership = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        membership.Membership.Cancelar();
        await repository.Actualizar(membership.Membership);
    }
}
