using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.MembershipPlans.Commands.CreateMembershipPlan;

public sealed record CreateMembershipPlanCommand(
    Guid IdSede,
    string Nombre,
    int DuracionValor,
    string UnidadDuracion,
    decimal Precio,
    string Moneda) : IRequest<Guid>;
