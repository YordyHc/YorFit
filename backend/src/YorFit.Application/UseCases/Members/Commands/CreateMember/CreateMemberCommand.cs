using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Members.Commands.CreateMember;

public record CreateMemberCommand(
    Guid IdPersona,
    string CodigoSocio,
    DateOnly FechaIngreso,
    Guid IdPlan,
    DateOnly FechaInicio,
    IReadOnlyCollection<Guid>? IdPromociones
) : IRequest<Guid>;
