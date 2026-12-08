using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class MembershipPlanRepository(ApplicationDbContext context) : IMembershipPlanRepository
{
    public async Task Agregar(MembershipPlan plan)
    {
        context.MembershipPlans.Add(plan);
        await context.SaveChangesAsync();
    }

    public async Task<MembershipPlan?> ObtenerPorId(Guid id) =>
        await context.MembershipPlans.FirstOrDefaultAsync(plan => plan.Id == id);

    public async Task<List<MembershipPlan>> ObtenerPorIds(IReadOnlyCollection<Guid> ids) =>
        await context.MembershipPlans
            .AsNoTracking()
            .Where(plan => ids.Contains(plan.Id))
            .ToListAsync();

    public async Task<List<MembershipPlan>> ObtenerFiltrado(Guid? idSede, string? nombre, string? estado)
        => await AplicarFiltros(idSede, nombre, estado)
            .OrderBy(plan => plan.Nombre)
            .ToListAsync();

    public Task<PagedResult<MembershipPlan>> ObtenerFiltradoPaginado(
        Guid? idSede,
        string? nombre,
        string? estado,
        int offset,
        int pageSize) =>
        AplicarFiltros(idSede, nombre, estado)
            .OrderBy(plan => plan.Nombre)
            .ThenBy(plan => plan.Id)
            .ToPagedResultAsync(offset, pageSize);

    private IQueryable<MembershipPlan> AplicarFiltros(
        Guid? idSede,
        string? nombre,
        string? estado)
    {
        var query = context.MembershipPlans.AsNoTracking();

        if (idSede.HasValue)
            query = query.Where(plan => plan.IdSede == idSede.Value);

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var filtro = nombre.Trim();
            query = query.Where(plan => plan.Nombre.Contains(filtro));
        }

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(plan => plan.Estado == estado.Trim().ToUpperInvariant());

        return query;
    }

    public async Task Actualizar(MembershipPlan plan)
    {
        context.MembershipPlans.Update(plan);
        await context.SaveChangesAsync();
    }
}
