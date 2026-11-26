using System.Net;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Auditorias.Commands.RegistrarAuditoria;

public record RegistrarAuditoriaCommand(
    Guid? IdUsuario,
    string Accion,
    string Entidad,
    Guid? IdRegistro,
    string? Detalle,
    IPAddress? DireccionIp) : IRequest<Guid>;
