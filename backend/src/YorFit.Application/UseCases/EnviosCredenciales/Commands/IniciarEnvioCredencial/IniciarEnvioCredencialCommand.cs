using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.EnviosCredenciales.Commands.IniciarEnvioCredencial;

public record IniciarEnvioCredencialCommand(Guid IdUsuario, string Canal) : IRequest<Guid>;
