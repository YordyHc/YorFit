using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Commands.UpdateMembershipPlan;

public sealed record UpdateMembershipPlanCommand(
    Guid Id,
    string Nombre,
    int DuracionValor,
    string UnidadDuracion,
    decimal Precio,
    string Moneda) : IRequest;
