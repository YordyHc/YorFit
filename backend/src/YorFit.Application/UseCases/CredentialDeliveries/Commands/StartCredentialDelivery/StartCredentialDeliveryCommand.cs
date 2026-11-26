using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.CredentialDeliveries.Commands.StartCredentialDelivery;

public record StartCredentialDeliveryCommand(Guid IdUsuario, string Canal) : IRequest<Guid>;
