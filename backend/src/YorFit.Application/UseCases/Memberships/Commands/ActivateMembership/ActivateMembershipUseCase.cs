using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Commands.ActivateMembership;

public sealed class ActivateMembershipUseCase(IMembershipRepository repository)
    : IRequestHandler<ActivateMembershipCommand>
{
    public async Task Handle(ActivateMembershipCommand command)
    {
        var membership = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        membership.Membership.Activar();
        await repository.Actualizar(membership.Membership);
    }
}
