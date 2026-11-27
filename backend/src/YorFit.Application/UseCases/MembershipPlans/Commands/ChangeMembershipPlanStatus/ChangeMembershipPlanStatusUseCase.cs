using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Commands.ChangeMembershipPlanStatus;

public sealed class ChangeMembershipPlanStatusUseCase(IMembershipPlanRepository repository)
    : IRequestHandler<ChangeMembershipPlanStatusCommand>
{
    public async Task Handle(ChangeMembershipPlanStatusCommand command)
    {
        var plan = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        if (command.Activo)
            plan.Activar();
        else
            plan.Desactivar();

        await repository.Actualizar(plan);
    }
}
