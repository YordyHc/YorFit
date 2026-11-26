using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.EnviosCredenciales.Commands.RegistrarResultadoEnvio;

public record RegistrarResultadoEnvioCommand(Guid Id, bool Enviado, string? CodigoError) : IRequest;
