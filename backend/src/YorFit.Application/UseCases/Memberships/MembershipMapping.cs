using YorFit.Application.Contracts;

namespace YorFit.Application.UseCases.Memberships;

internal static class MembershipMapping
{
    public static MembershipDto ToDto(MembershipWithPromotions item) =>
        new(
            item.Membership.Id,
            item.Membership.IdSocio,
            item.Membership.IdPlan,
            item.Membership.IdMembresiaAnterior,
            item.Membership.FechaCompra,
            item.Membership.FechaInicio,
            item.Membership.FechaFin,
            item.Membership.PrecioBase.Amount,
            item.Membership.DescuentoTotal.Amount,
            item.Membership.PrecioFinal.Amount,
            item.Membership.PrecioBase.Currency,
            item.Membership.Estado,
            item.Promociones
                .Select(promotion => new AppliedMembershipPromotionDto(
                    promotion.IdPromocion,
                    promotion.DescuentoAplicado.Amount,
                    promotion.DescuentoAplicado.Currency))
                .ToList());
}
