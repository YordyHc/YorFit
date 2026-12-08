using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class PromotionRepository(ApplicationDbContext context) : IPromotionRepository
{
    public async Task Agregar(Promotion promotion, IReadOnlyCollection<PromotionPlan> planes)
    {
        context.Promotions.Add(promotion);
        context.PromotionPlans.AddRange(planes);
        await context.SaveChangesAsync();
    }

    public async Task<PromotionWithPlans?> ObtenerPorId(Guid id)
    {
        var promotion = await context.Promotions.FirstOrDefaultAsync(item => item.Id == id);
        if (promotion is null)
            return null;

        var planIds = await context.PromotionPlans
            .AsNoTracking()
            .Where(item => item.IdPromocion == id)
            .Select(item => item.IdPlan)
            .ToListAsync();

        return new PromotionWithPlans(promotion, planIds);
    }

    public async Task<List<PromotionWithPlans>> ObtenerFiltrado(
        Guid? idSede,
        string? nombre,
        string? estado,
        DateOnly? vigenteEn)
    {
        var promotions = await AplicarFiltros(idSede, nombre, estado, vigenteEn)
            .OrderBy(item => item.Nombre)
            .ToListAsync();
        return await AgregarPlanes(promotions);
    }

    public async Task<PagedResult<PromotionWithPlans>> ObtenerFiltradoPaginado(
        Guid? idSede,
        string? nombre,
        string? estado,
        DateOnly? vigenteEn,
        int offset,
        int pageSize)
    {
        var page = await AplicarFiltros(idSede, nombre, estado, vigenteEn)
            .OrderBy(item => item.Nombre)
            .ThenBy(item => item.Id)
            .ToPagedResultAsync(offset, pageSize);
        var items = await AgregarPlanes(page.Items);
        return new PagedResult<PromotionWithPlans>(items, page.TotalCount);
    }

    private IQueryable<Promotion> AplicarFiltros(
        Guid? idSede,
        string? nombre,
        string? estado,
        DateOnly? vigenteEn)
    {
        var query = context.Promotions.AsNoTracking();

        if (idSede.HasValue)
            query = query.Where(item => item.IdSede == idSede.Value);

        if (!string.IsNullOrWhiteSpace(nombre))
        {
            var filtro = nombre.Trim();
            query = query.Where(item => item.Nombre.Contains(filtro));
        }

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(item => item.Estado == estado.Trim().ToUpperInvariant());

        if (vigenteEn.HasValue)
        {
            query = query.Where(item =>
                item.Estado == Promotion.EstadoActivo &&
                item.FechaInicio <= vigenteEn.Value &&
                item.FechaFin >= vigenteEn.Value);
        }

        return query;
    }

    private async Task<List<PromotionWithPlans>> AgregarPlanes(
        IReadOnlyCollection<Promotion> promotions)
    {
        if (promotions.Count == 0)
            return [];

        var promotionIds = promotions.Select(item => item.Id).ToArray();
        var planLinks = await context.PromotionPlans
            .AsNoTracking()
            .Where(item => promotionIds.Contains(item.IdPromocion))
            .ToListAsync();

        return promotions
            .Select(item => new PromotionWithPlans(
                item,
                planLinks
                    .Where(link => link.IdPromocion == item.Id)
                    .Select(link => link.IdPlan)
                    .ToList()))
            .ToList();
    }

    public async Task Actualizar(Promotion promotion)
    {
        context.Promotions.Update(promotion);
        await context.SaveChangesAsync();
    }

    public async Task Actualizar(Promotion promotion, IReadOnlyCollection<PromotionPlan> planes)
    {
        var existingLinks = await context.PromotionPlans
            .Where(item => item.IdPromocion == promotion.Id)
            .ToListAsync();

        var targetPlanIds = planes.Select(item => item.IdPlan).ToHashSet();
        var existingPlanIds = existingLinks.Select(item => item.IdPlan).ToHashSet();

        context.PromotionPlans.RemoveRange(
            existingLinks.Where(item => !targetPlanIds.Contains(item.IdPlan)));
        context.PromotionPlans.AddRange(
            planes.Where(item => !existingPlanIds.Contains(item.IdPlan)));

        context.Promotions.Update(promotion);
        await context.SaveChangesAsync();
    }
}
