using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;

internal static class MembershipPlanMapping
{
    public static MembershipPlanDto ToDto(MembershipPlan plan) =>
        new(
            plan.Id,
            plan.IdSede,
            plan.Nombre,
            plan.DuracionValor,
            plan.UnidadDuracion,
            plan.Precio.Amount,
            plan.Precio.Currency,
            plan.Estado);
}
