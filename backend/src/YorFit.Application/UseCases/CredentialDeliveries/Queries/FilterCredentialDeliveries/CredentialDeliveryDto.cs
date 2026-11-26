namespace YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;

public record CredentialDeliveryDto(
    Guid Id,
    Guid IdUsuario,
    string Canal,
    string Estado,
    int Intentos,
    DateTimeOffset FechaIntento,
    DateTimeOffset? FechaEnvio,
    string? CodigoError);
