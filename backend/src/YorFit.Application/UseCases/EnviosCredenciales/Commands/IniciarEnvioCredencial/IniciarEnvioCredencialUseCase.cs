using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.EnviosCredenciales.Commands.IniciarEnvioCredencial;

public class IniciarEnvioCredencialUseCase(
    IUserRepository userRepository,
    IEnvioCredencialRepository envioRepository)
    : IRequestHandler<IniciarEnvioCredencialCommand, Guid>
{
    public async Task<Guid> Handle(IniciarEnvioCredencialCommand command)
    {
        if (await userRepository.ObtenerPorId(command.IdUsuario) is null)
            throw new NotFoundException();

        var envio = EnvioCredencial.Crear(command.IdUsuario, command.Canal);
        await envioRepository.Agregar(envio);
        return envio.Id;
    }
}
