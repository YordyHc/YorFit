using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.Audits.Queries.FilterAudits;

public class FilterAuditsUseCase(IAuditRepository repository)
    : IRequestHandler<FilterAuditsQuery, PagedResult<AuditDto>>
{
    public async Task<PagedResult<AuditDto>> Handle(FilterAuditsQuery query)
    {
        ValidarPaginacion(query.Pagina, query.TamanoPagina);

        if (query.Desde.HasValue && query.Hasta.HasValue && query.Desde > query.Hasta)
            throw new BusinessRuleException("La fecha inicial no puede ser posterior a la fecha final.");

        var omitir = (query.Pagina - 1) * query.TamanoPagina;
        var totalCount = await repository.ContarFiltrado(
            query.IdUsuario,
            query.Entidad,
            query.IdRegistro,
            query.Desde,
            query.Hasta);
        var audits = await repository.ObtenerFiltrado(
            query.IdUsuario,
            query.Entidad,
            query.IdRegistro,
            query.Desde,
            query.Hasta,
            omitir,
            query.TamanoPagina);

        var items = audits.Select(audit => new AuditDto(
            audit.Id,
            audit.IdUsuario,
            audit.Accion,
            audit.Entidad,
            audit.IdRegistro,
            audit.Detalle,
            audit.FechaHora,
            audit.DireccionIp)).ToList();

        return new PagedResult<AuditDto>(items, totalCount);
    }

    private static void ValidarPaginacion(int pagina, int tamanoPagina)
    {
        if (pagina < 1)
            throw new BusinessRuleException("La página debe ser mayor que cero.");

        if (tamanoPagina < 1 || tamanoPagina > 100)
            throw new BusinessRuleException("El tamaño de página debe estar entre 1 y 100.");

        if (pagina > int.MaxValue / tamanoPagina)
            throw new BusinessRuleException("La página solicitada está fuera del rango permitido.");
    }
}
