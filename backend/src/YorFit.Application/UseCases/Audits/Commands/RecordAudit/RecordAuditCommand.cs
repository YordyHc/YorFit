using System.Net;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Audits.Commands.RecordAudit;

public record RecordAuditCommand(
    Guid? IdUsuario,
    string Accion,
    string Entidad,
    Guid? IdRegistro,
    string? Detalle,
    IPAddress? DireccionIp) : IRequest<Guid>;
