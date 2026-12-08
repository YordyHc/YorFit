using YorFit.Domain.Entities;

namespace YorFit.Application.Contracts;

public interface IAuditRepository
{
    Task Agregar(Audit auditoria);
    Task<List<Audit>> ObtenerFiltrado(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta,
        int omitir,
        int tomar);
    Task<int> ContarFiltrado(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta);
}
