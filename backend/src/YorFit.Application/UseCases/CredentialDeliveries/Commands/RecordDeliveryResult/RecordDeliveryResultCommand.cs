using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.CredentialDeliveries.Commands.RecordDeliveryResult;

public record RecordDeliveryResultCommand(Guid Id, bool Enviado, string? CodigoError) : IRequest;
