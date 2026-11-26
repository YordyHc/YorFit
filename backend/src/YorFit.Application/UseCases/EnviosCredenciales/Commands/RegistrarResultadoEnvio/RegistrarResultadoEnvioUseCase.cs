using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.EnviosCredenciales.Commands.RegistrarResultadoEnvio;

public class RegistrarResultadoEnvioUseCase(IEnvioCredencialRepository repository)
    : IRequestHandler<RegistrarResultadoEnvioCommand>
{
    public async Task Handle(RegistrarResultadoEnvioCommand command)
    {
        var envio = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        if (command.Enviado)
            envio.RegistrarEnvio();
        else
            envio.RegistrarIntentoFallido(command.CodigoError ?? string.Empty);

        await repository.Actualizar(envio);
    }
}
