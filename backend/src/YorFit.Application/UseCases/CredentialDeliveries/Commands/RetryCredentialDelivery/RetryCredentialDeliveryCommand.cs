using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.CredentialDeliveries.Commands.RetryCredentialDelivery;

public record RetryCredentialDeliveryCommand(Guid Id) : IRequest;
