using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;

public record FilterCredentialDeliveriesQuery(
    Guid? IdUsuario,
    string? Estado,
    int Pagina = 1,
    int TamanoPagina = 50) : IRequest<PagedResult<CredentialDeliveryDto>>;
