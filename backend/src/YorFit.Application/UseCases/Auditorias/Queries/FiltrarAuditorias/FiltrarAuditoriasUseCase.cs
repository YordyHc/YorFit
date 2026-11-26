using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.Auditorias.Queries.FiltrarAuditorias;

public class FiltrarAuditoriasUseCase(IAuditoriaRepository repository)
    : IRequestHandler<FiltrarAuditoriasQuery, List<AuditoriaDTO>>
{
    public async Task<List<AuditoriaDTO>> Handle(FiltrarAuditoriasQuery query)
    {
        ValidarPaginacion(query.Pagina, query.TamanoPagina);

        if (query.Desde.HasValue && query.Hasta.HasValue && query.Desde > query.Hasta)
            throw new BusinessRuleException("La fecha inicial no puede ser posterior a la fecha final.");

        var omitir = (query.Pagina - 1) * query.TamanoPagina;
        var auditorias = await repository.ObtenerFiltrado(
            query.IdUsuario,
            query.Entidad,
            query.IdRegistro,
            query.Desde,
            query.Hasta,
            omitir,
            query.TamanoPagina);

        return auditorias.Select(auditoria => new AuditoriaDTO(
            auditoria.Id,
            auditoria.IdUsuario,
            auditoria.Accion,
            auditoria.Entidad,
            auditoria.IdRegistro,
            auditoria.Detalle,
            auditoria.FechaHora,
            auditoria.DireccionIp)).ToList();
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
