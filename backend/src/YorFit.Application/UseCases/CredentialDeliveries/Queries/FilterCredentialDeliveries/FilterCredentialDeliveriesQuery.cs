using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;

public record FilterCredentialDeliveriesQuery(
    Guid? IdUsuario,
    string? Estado,
    int Pagina = 1,
    int TamanoPagina = 50) : IRequest<List<CredentialDeliveryDto>>;
