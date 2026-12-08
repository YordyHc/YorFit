using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Audits.Queries.FilterAudits;

public record FilterAuditsQuery(
    Guid? IdUsuario,
    string? Entidad,
    Guid? IdRegistro,
    DateTimeOffset? Desde,
    DateTimeOffset? Hasta,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize) : IRequest<PagedResult<AuditDto>>;
