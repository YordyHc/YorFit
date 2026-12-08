using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;

public class FilterCredentialDeliveriesUseCase(ICredentialDeliveryRepository repository)
    : IRequestHandler<FilterCredentialDeliveriesQuery, PagedResult<CredentialDeliveryDto>>
{
    public async Task<PagedResult<CredentialDeliveryDto>> Handle(FilterCredentialDeliveriesQuery query)
    {
        if (query.Pagina < 1)
            throw new BusinessRuleException("La página debe ser mayor que cero.");

        if (query.TamanoPagina < 1 || query.TamanoPagina > 100)
            throw new BusinessRuleException("El tamaño de página debe estar entre 1 y 100.");

        if (query.Pagina > int.MaxValue / query.TamanoPagina)
            throw new BusinessRuleException("La página solicitada está fuera del rango permitido.");

        var totalCount = await repository.ContarFiltrado(query.IdUsuario, query.Estado);
        var deliveries = await repository.ObtenerFiltrado(
            query.IdUsuario,
            query.Estado,
            (query.Pagina - 1) * query.TamanoPagina,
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
