using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Memberships.Commands.CreateMembership;

public sealed record CreateMembershipCommand(
    Guid IdSocio,
    Guid IdPlan,
    Guid? IdMembresiaAnterior,
    DateOnly FechaInicio,
    IReadOnlyCollection<Guid>? IdPromociones) : IRequest<Guid>;
