using YorFit.Domain.Exceptions;

namespace YorFit.Domain.Entities;

public class PromotionPlan
{
    public Guid IdPromocion { get; private set; }
    public Guid IdPlan { get; private set; }

    public static PromotionPlan Crear(Promotion promocion, MembershipPlan plan)
    {
        if (promocion is null)
            throw new BusinessRuleException("La promoción es requerida.");

        if (plan is null)
            throw new BusinessRuleException("El plan es requerido.");

        if (promocion.IdSede != plan.IdSede)
            throw new BusinessRuleException("La promoción y el plan deben pertenecer a la misma sede.");

        return new PromotionPlan
        {
            IdPromocion = promocion.Id,
            IdPlan = plan.Id
        };
    }
}
