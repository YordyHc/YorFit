using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class EmployeeRepository(ApplicationDbContext context) : IEmployeeRepository
{
    public async Task AgregarRegistroCompleto(Person person, User user, Employee employee)
    {
        context.Add(person);
        context.Add(user);
        context.Add(employee);
        await context.SaveChangesAsync();
    }

    public async Task<Employee?> ObtenerPorId(Guid id)
    {
        return await context.Employees.FirstOrDefaultAsync(employee => employee.Id == id);
    }

    public async Task<List<Employee>> ObtenerFiltrado(string? cargo, Guid? idPersona, bool? estado)
        => await AplicarFiltros(cargo, idPersona, estado).ToListAsync();

    public Task<PagedResult<Employee>> ObtenerFiltradoPaginado(
        string? cargo,
        Guid? idPersona,
        bool? estado,
        int offset,
        int pageSize) =>
        AplicarFiltros(cargo, idPersona, estado)
            .OrderBy(employee => employee.Cargo)
            .ThenBy(employee => employee.Id)
            .ToPagedResultAsync(offset, pageSize);

    private IQueryable<Employee> AplicarFiltros(string? cargo, Guid? idPersona, bool? estado)
    {
        var query = context.Employees.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(cargo))
        {
            var filtro = cargo.Trim();
            query = query.Where(employee => employee.Cargo.Contains(filtro));
        }

        if (idPersona.HasValue)
            query = query.Where(employee => employee.IdPersona == idPersona.Value);

        if (estado.HasValue)
            query = query.Where(employee => employee.Estado == estado.Value);

        return query;
    }

    public async Task Actualizar(Employee employee)
    {
        context.Update(employee);
        await context.SaveChangesAsync();
    }

    public async Task Eliminar(Employee employee)
    {
        context.Employees.Remove(employee);
        await context.SaveChangesAsync();
    }
}
