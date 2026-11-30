using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Memberships.Commands.CreateMembership;

public sealed class CreateMembershipUseCase(
    IMemberRepository memberRepository,
    IMembershipPlanRepository planRepository,
    IBranchRepository branchRepository,
    IPromotionRepository promotionRepository,
    IMembershipRepository membershipRepository) : IRequestHandler<CreateMembershipCommand, Guid>
{
    public async Task<Guid> Handle(CreateMembershipCommand command)
    {
        if (await memberRepository.ObtenerPorId(command.IdSocio) is null)
            throw new NotFoundException();

        var plan = await planRepository.ObtenerPorId(command.IdPlan)
            ?? throw new NotFoundException();

        Membership? previous = null;
        if (command.IdMembresiaAnterior.HasValue)
        {
            var previousDetails = await membershipRepository.ObtenerPorId(command.IdMembresiaAnterior.Value)
                ?? throw new NotFoundException();
            previous = previousDetails.Membership;

            if (previous.IdSocio != command.IdSocio)
                throw new BusinessRuleException("La membresía anterior debe pertenecer al mismo socio.");

            if (previous.FechaFin >= command.FechaInicio)
                throw new BusinessRuleException("La renovación debe iniciar después del último día de la membresía anterior.");
        }

        var branch = await branchRepository.ObtenerPorId(plan.IdSede)
            ?? throw new NotFoundException();
        var fechaCompra = branch.ObtenerFechaLocal(DateTimeOffset.UtcNow);
        var membership = Membership.Crear(
            command.IdSocio,
            plan,
            previous?.Id,
            fechaCompra,
            command.FechaInicio);

        var promotionIds = command.IdPromociones ?? Array.Empty<Guid>();
        if (promotionIds.Any(id => id == Guid.Empty))
            throw new BusinessRuleException("La selección contiene un identificador de promoción vacío.");

        if (promotionIds.Distinct().Count() != promotionIds.Count)
            throw new BusinessRuleException("No se puede aplicar la misma promoción más de una vez.");

        var appliedPromotions = new List<MembershipPromotion>();
        foreach (var promotionId in promotionIds)
        {
            var detail = await promotionRepository.ObtenerPorId(promotionId)
                ?? throw new NotFoundException();
            var promotion = detail.Promotion;

            if (!promotion.EstaVigente(fechaCompra))
                throw new BusinessRuleException($"La promoción {promotion.Nombre} no está vigente en la fecha de compra.");

            if (!detail.IdPlanes.Contains(plan.Id) || promotion.IdSede != plan.IdSede)
                throw new BusinessRuleException($"La promoción {promotion.Nombre} no aplica al plan seleccionado.");

            var calculatedDiscount = promotion.CalcularDescuento(plan.Precio);
            if (calculatedDiscount.Amount <= 0)
                throw new BusinessRuleException($"La promoción {promotion.Nombre} no genera un descuento aplicable.");

            var remainingAmount = membership.PrecioBase.Amount - membership.DescuentoTotal.Amount;
            if (remainingAmount <= 0)
                throw new BusinessRuleException("Las promociones seleccionadas ya cubren el precio total de la membresía.");

            var appliedAmount = Money.Crear(
                Math.Min(calculatedDiscount.Amount, remainingAmount),
                membership.PrecioBase.Currency);

            appliedPromotions.Add(MembershipPromotion.Crear(membership, promotionId, appliedAmount));
            membership.AplicarDescuento(appliedAmount);
        }

        await membershipRepository.Agregar(membership, appliedPromotions);
        return membership.Id;
    }
}
