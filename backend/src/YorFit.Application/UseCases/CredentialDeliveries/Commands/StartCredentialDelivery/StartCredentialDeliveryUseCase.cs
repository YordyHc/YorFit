using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.CredentialDeliveries.Commands.StartCredentialDelivery;

public class StartCredentialDeliveryUseCase(
    IUserRepository userRepository,
    ICredentialDeliveryRepository deliveryRepository)
    : IRequestHandler<StartCredentialDeliveryCommand, Guid>
{
    public async Task<Guid> Handle(StartCredentialDeliveryCommand command)
    {
        if (await userRepository.ObtenerPorId(command.IdUsuario) is null)
            throw new NotFoundException();

        var delivery = CredentialDelivery.Crear(command.IdUsuario, command.Canal);
        await deliveryRepository.Agregar(delivery);
        return delivery.Id;
    }
}
