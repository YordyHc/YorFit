using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.Memberships.Commands.ExpireMembership;

public sealed class ExpireMembershipUseCase(
    IMembershipRepository repository,
    IMembershipPlanRepository planRepository,
    IBranchRepository branchRepository)
    : IRequestHandler<ExpireMembershipCommand>
{
    public async Task Handle(ExpireMembershipCommand command)
    {
        var membership = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        var plan = await planRepository.ObtenerPorId(membership.Membership.IdPlan)
            ?? throw new NotFoundException();
        var branch = await branchRepository.ObtenerPorId(plan.IdSede)
            ?? throw new NotFoundException();
        var fechaActual = branch.ObtenerFechaLocal(DateTimeOffset.UtcNow);
        if (fechaActual <= membership.Membership.FechaFin)
            throw new BusinessRuleException("La membresía solo puede vencer después de su último día de acceso.");

        membership.Membership.MarcarVencida();
        await repository.Actualizar(membership.Membership);
    }
}
