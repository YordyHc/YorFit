using YorFit.Domain.Entities;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public interface IEmployeeRepository
{
    Task AgregarRegistroCompleto(Person person, User user, Employee employee);
    Task<Employee?> ObtenerPorId(Guid id);
    Task<List<Employee>> ObtenerFiltrado(string? cargo, Guid? idPersona, bool? estado);
    Task<PagedResult<Employee>> ObtenerFiltradoPaginado(
        string? cargo,
        Guid? idPersona,
        bool? estado,
        int offset,
        int pageSize);
    Task Actualizar(Employee employee);
    Task Eliminar(Employee employee);
}
