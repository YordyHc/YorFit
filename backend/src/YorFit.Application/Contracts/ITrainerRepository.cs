using YorFit.Domain.Entities;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public interface ITrainerRepository
{
    Task Agregar(Trainer trainer);
    Task<Trainer?> ObtenerPorId(Guid id);
    Task<List<Trainer>> ObtenerFiltrado(string? especialidad, Guid? idEmpleado, bool? estado);
    Task<PagedResult<Trainer>> ObtenerFiltradoPaginado(
        string? especialidad,
        Guid? idEmpleado,
        bool? estado,
        int offset,
        int pageSize);
    Task Actualizar(Trainer trainer);
    Task Eliminar(Trainer trainer);
}
