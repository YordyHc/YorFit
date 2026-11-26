using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.EnviosCredenciales.Commands.ReintentarEnvioCredencial;

public record ReintentarEnvioCredencialCommand(Guid Id) : IRequest;
