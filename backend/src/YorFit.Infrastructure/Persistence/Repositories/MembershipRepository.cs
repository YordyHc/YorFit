using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class MembershipRepository(ApplicationDbContext context) : IMembershipRepository
{
    public async Task Agregar(
        Membership membership,
        IReadOnlyCollection<MembershipPromotion> promociones)
    {
        context.Memberships.Add(membership);
        context.MembershipPromotions.AddRange(promociones);
        await context.SaveChangesAsync();
    }

    public async Task<MembershipWithPromotions?> ObtenerPorId(Guid id)
    {
        var membership = await context.Memberships.FirstOrDefaultAsync(item => item.Id == id);
        if (membership is null)
            return null;

        var promotions = await context.MembershipPromotions
            .AsNoTracking()
            .Where(item => item.IdMembresia == id)
            .ToListAsync();

        return new MembershipWithPromotions(membership, promotions);
    }

    public async Task<List<MembershipWithPromotions>> ObtenerHistorial(Guid idSocio, string? estado)
    {
        var memberships = await AplicarFiltrosHistorial(idSocio, estado)
            .OrderByDescending(item => item.FechaCompra)
            .ThenByDescending(item => item.FechaInicio)
            .ToListAsync();

        return await CargarPromociones(memberships);
    }

    public async Task<PagedResult<MembershipWithPromotions>> ObtenerHistorialPaginado(
        Guid idSocio,
        string? estado,
        int offset,
        int pageSize)
    {
        var query = AplicarFiltrosHistorial(idSocio, estado);
        var totalCount = await query.CountAsync();
        var memberships = await query
            .OrderByDescending(item => item.FechaCompra)
            .ThenByDescending(item => item.FechaInicio)
            .ThenBy(item => item.Id)
            .Skip(offset)
            .Take(pageSize)
            .ToListAsync();
        var items = await CargarPromociones(memberships);
        return new PagedResult<MembershipWithPromotions>(items, totalCount);
    }

    private IQueryable<Membership> AplicarFiltrosHistorial(Guid idSocio, string? estado)
    {
        var query = context.Memberships
            .AsNoTracking()
            .Where(item => item.IdSocio == idSocio);

        if (!string.IsNullOrWhiteSpace(estado))
            query = query.Where(item => item.Estado == estado.Trim().ToUpperInvariant());

        return query;
    }

    private async Task<List<MembershipWithPromotions>> CargarPromociones(
        List<Membership> memberships)
    {
        if (memberships.Count == 0)
            return [];

        var membershipIds = memberships.Select(item => item.Id).ToArray();
        var promotions = await context.MembershipPromotions
            .AsNoTracking()
            .Where(item => membershipIds.Contains(item.IdMembresia))
            .ToListAsync();

        return memberships
            .Select(item => new MembershipWithPromotions(
                item,
                promotions.Where(promotion => promotion.IdMembresia == item.Id).ToList()))
            .ToList();
    }

    public async Task<bool> TieneMembresiaVigentePorPersona(
        Guid idPersona,
        DateTimeOffset instanteUtc,
        CancellationToken cancellationToken)
    {
        var membresias = await (
            from socio in context.Members.AsNoTracking()
            join membership in context.Memberships.AsNoTracking()
                on socio.Id equals membership.IdSocio
            join plan in context.MembershipPlans.AsNoTracking()
                on membership.IdPlan equals plan.Id
            join branch in context.Branchs.AsNoTracking()
                on plan.IdSede equals branch.Id
            where socio.IdPersona == idPersona &&
                  socio.Estado &&
                  membership.Estado == Membership.EstadoActiva
            select new
            {
                membership.FechaInicio,
                membership.FechaFin,
                branch.ZonaHoraria
            })
            .ToListAsync(cancellationToken);

        return membresias.Any(membership =>
        {
            var fechaLocal = Branch.ObtenerFechaLocal(instanteUtc, membership.ZonaHoraria);
            return membership.FechaInicio <= fechaLocal &&
                   fechaLocal <= membership.FechaFin;
        });
    }

    public async Task Actualizar(Membership membership)
    {
        context.Memberships.Update(membership);
        await context.SaveChangesAsync();
    }

    public async Task<int> VencerMembresiasVencidas(
        DateTimeOffset instanteUtc,
        CancellationToken cancellationToken)
    {
        var sedesConMembresiasActivas = await (
            from membership in context.Memberships.AsNoTracking()
            join plan in context.MembershipPlans.AsNoTracking()
                on membership.IdPlan equals plan.Id
            join branch in context.Branchs.AsNoTracking()
                on plan.IdSede equals branch.Id
            where membership.Estado == Membership.EstadoActiva
            select new { branch.Id, branch.ZonaHoraria })
            .Distinct()
            .ToListAsync(cancellationToken);

        var cantidadVencida = 0;

        foreach (var grupoSedes in sedesConMembresiasActivas
                     .GroupBy(sede => sede.ZonaHoraria))
        {
            var fechaLocal = Branch.ObtenerFechaLocal(instanteUtc, grupoSedes.Key);
            var idsSedes = grupoSedes.Select(sede => sede.Id).ToArray();

            cantidadVencida += await context.Memberships
                .Where(membership =>
                    membership.Estado == Membership.EstadoActiva &&
                    membership.FechaFin < fechaLocal)
                .Where(membership => context.MembershipPlans.Any(plan =>
                    plan.Id == membership.IdPlan &&
                    idsSedes.Contains(plan.IdSede)))
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(
                        membership => membership.Estado,
                        Membership.EstadoVencida),
                    cancellationToken);
        }

        return cantidadVencida;
    }
}
