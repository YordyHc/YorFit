using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.MembershipPlans.Commands.CreateMembershipPlan;

public sealed class CreateMembershipPlanUseCase(
    IMembershipPlanRepository planRepository,
    IBranchRepository branchRepository) : IRequestHandler<CreateMembershipPlanCommand, Guid>
{
    public async Task<Guid> Handle(CreateMembershipPlanCommand command)
    {
        if (await branchRepository.ObtenerPorId(command.IdSede) is null)
            throw new NotFoundException();

        var plan = MembershipPlan.Crear(
            command.IdSede,
            command.Nombre,
            command.DuracionValor,
            command.UnidadDuracion,
            Money.Crear(command.Precio, command.Moneda));

        await planRepository.Agregar(plan);
        return plan.Id;
    }
}
