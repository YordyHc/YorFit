using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.CredentialDeliveries.Commands.RecordDeliveryResult;

public class RecordDeliveryResultUseCase(ICredentialDeliveryRepository repository)
    : IRequestHandler<RecordDeliveryResultCommand>
{
    public async Task Handle(RecordDeliveryResultCommand command)
    {
        var delivery = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        if (command.Enviado)
            delivery.RegistrarEnvio();
        else
            delivery.RegistrarIntentoFallido(command.CodigoError ?? string.Empty);

        await repository.Actualizar(delivery);
    }
}
