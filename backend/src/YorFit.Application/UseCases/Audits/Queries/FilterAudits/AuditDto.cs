using System.Net;

namespace YorFit.Application.UseCases.Audits.Queries.FilterAudits;

public record AuditDto(
    Guid Id,
    Guid? IdUsuario,
    string Accion,
    string Entidad,
    Guid? IdRegistro,
    string? Detalle,
    DateTimeOffset FechaHora,
    IPAddress? DireccionIp);
