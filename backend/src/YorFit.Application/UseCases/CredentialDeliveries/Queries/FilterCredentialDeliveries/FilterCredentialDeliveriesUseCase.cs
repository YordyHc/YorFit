using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;

public class FilterCredentialDeliveriesUseCase(ICredentialDeliveryRepository repository)
    : IRequestHandler<FilterCredentialDeliveriesQuery, PagedResult<CredentialDeliveryDto>>
{
    public async Task<PagedResult<CredentialDeliveryDto>> Handle(FilterCredentialDeliveriesQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);

        var totalCount = await repository.ContarFiltrado(query.IdUsuario, query.Estado);
        var deliveries = await repository.ObtenerFiltrado(
            query.IdUsuario,
            query.Estado,
            offset,
            query.TamanoPagina);

        var items = deliveries.Select(delivery => new CredentialDeliveryDto(
            delivery.Id,
            delivery.IdUsuario,
            delivery.Canal,
            delivery.Estado,
            delivery.Intentos,
            delivery.FechaIntento,
            delivery.FechaEnvio,
            delivery.CodigoError)).ToList();

        return new PagedResult<CredentialDeliveryDto>(items, totalCount);
    }
}
