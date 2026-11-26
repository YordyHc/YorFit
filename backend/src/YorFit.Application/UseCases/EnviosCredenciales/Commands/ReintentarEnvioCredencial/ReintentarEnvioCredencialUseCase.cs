using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.EnviosCredenciales.Commands.ReintentarEnvioCredencial;

public class ReintentarEnvioCredencialUseCase(IEnvioCredencialRepository repository)
    : IRequestHandler<ReintentarEnvioCredencialCommand>
{
    public async Task Handle(ReintentarEnvioCredencialCommand command)
    {
        var envio = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        if (envio.Estado != EnvioCredencial.EstadoFallido)
            throw new BusinessRuleException("Solo se pueden reintentar envíos fallidos.");

        envio.IniciarReintento();
        await repository.Actualizar(envio);
    }
}
