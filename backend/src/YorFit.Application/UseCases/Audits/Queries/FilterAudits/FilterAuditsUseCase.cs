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
        var omitir = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);

        if (query.Desde.HasValue && query.Hasta.HasValue && query.Desde > query.Hasta)
            throw new BusinessRuleException("La fecha inicial no puede ser posterior a la fecha final.");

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
}
