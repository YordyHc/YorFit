using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.MembershipPlans.Commands.UpdateMembershipPlan;

public sealed class UpdateMembershipPlanUseCase(IMembershipPlanRepository repository)
    : IRequestHandler<UpdateMembershipPlanCommand>
{
    public async Task Handle(UpdateMembershipPlanCommand command)
    {
        var plan = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        plan.Actualizar(
            command.Nombre,
            command.DuracionValor,
            command.UnidadDuracion,
            Money.Crear(command.Precio, command.Moneda));

        await repository.Actualizar(plan);
    }
}
