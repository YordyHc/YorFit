using System.Net;

namespace YorFit.Application.UseCases.Auditorias.Queries.FiltrarAuditorias;

public record AuditoriaDTO(
    Guid Id,
    Guid? IdUsuario,
    string Accion,
    string Entidad,
    Guid? IdRegistro,
    string? Detalle,
    DateTimeOffset FechaHora,
    IPAddress? DireccionIp);
