using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Memberships;

public sealed class MembershipBuilder(
    IMembershipPlanRepository planRepository,
    IBranchRepository branchRepository,
    IPromotionRepository promotionRepository,
    IMembershipRepository membershipRepository)
{
    public async Task<(Membership Membership, IReadOnlyCollection<MembershipPromotion> Promotions)> Crear(
        Member member,
        Guid idPlan,
        Guid? idMembresiaAnterior,
        DateOnly? fechaInicio,
        IReadOnlyCollection<Guid>? idPromociones)
    {
        var plan = await planRepository.ObtenerPorId(idPlan)
            ?? throw new NotFoundException();

        Membership? previous = null;
        if (idMembresiaAnterior.HasValue)
        {
            var previousDetails = await membershipRepository.ObtenerPorId(idMembresiaAnterior.Value)
                ?? throw new NotFoundException();
            previous = previousDetails.Membership;

            if (previous.IdSocio != member.Id)
                throw new BusinessRuleException("La membresía anterior debe pertenecer al mismo socio.");
        }

        var branch = await branchRepository.ObtenerPorId(plan.IdSede)
            ?? throw new NotFoundException();
        var fechaCompra = branch.ObtenerFechaLocal(DateTimeOffset.UtcNow);
        var fechaInicioEfectiva = fechaInicio ?? fechaCompra;

        if (previous is not null && previous.FechaFin >= fechaInicioEfectiva)
            throw new BusinessRuleException("La renovación debe iniciar después del último día de la membresía anterior.");

        var membership = Membership.Crear(
            member.Id,
            plan,
            previous?.Id,
            fechaCompra,
            fechaInicioEfectiva);

        var promotionIds = idPromociones ?? Array.Empty<Guid>();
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

        return (membership, appliedPromotions);
    }
}
