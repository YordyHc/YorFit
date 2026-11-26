using YorFit.Domain.Entities;

namespace YorFit.Application.Contracts;

public interface IAuditoriaRepository
{
    Task Agregar(Auditoria auditoria);
    Task<List<Auditoria>> ObtenerFiltrado(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta,
        int omitir,
        int tomar);
}
