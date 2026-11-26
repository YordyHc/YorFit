using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Auditorias.Queries.FiltrarAuditorias;

public record FiltrarAuditoriasQuery(
    Guid? IdUsuario,
    string? Entidad,
    Guid? IdRegistro,
    DateTimeOffset? Desde,
    DateTimeOffset? Hasta,
    int Pagina = 1,
    int TamanoPagina = 50) : IRequest<List<AuditoriaDTO>>;
