using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.CredentialDeliveries.Commands.RetryCredentialDelivery;

public class RetryCredentialDeliveryUseCase(ICredentialDeliveryRepository repository)
    : IRequestHandler<RetryCredentialDeliveryCommand>
{
    public async Task Handle(RetryCredentialDeliveryCommand command)
    {
        var delivery = await repository.ObtenerPorId(command.Id)
            ?? throw new NotFoundException();

        if (delivery.Estado != CredentialDelivery.EstadoFallido)
            throw new BusinessRuleException("Solo se pueden reintentar envíos fallidos.");

        delivery.IniciarReintento();
        await repository.Actualizar(delivery);
    }
}
