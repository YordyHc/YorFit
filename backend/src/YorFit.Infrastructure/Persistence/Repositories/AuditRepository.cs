using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class AuditRepository(ApplicationDbContext context) : IAuditRepository
{
    public async Task Agregar(Audit auditoria)
    {
        context.Audits.Add(auditoria);
        await context.SaveChangesAsync();
    }

    public async Task<List<Audit>> ObtenerFiltrado(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta,
        int omitir,
        int tomar)
    {
        return await AplicarFiltros(idUsuario, entidad, idRegistro, desde, hasta)
            .OrderByDescending(auditoria => auditoria.FechaHora)
            .Skip(omitir)
            .Take(tomar)
            .ToListAsync();
    }

    public Task<int> ContarFiltrado(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta) =>
        AplicarFiltros(idUsuario, entidad, idRegistro, desde, hasta).CountAsync();

    private IQueryable<Audit> AplicarFiltros(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta)
    {
        var query = context.Audits.AsNoTracking();

        if (idUsuario.HasValue)
            query = query.Where(auditoria => auditoria.IdUsuario == idUsuario.Value);

        if (!string.IsNullOrWhiteSpace(entidad))
            query = query.Where(auditoria => auditoria.Entidad == entidad.Trim());

        if (idRegistro.HasValue)
            query = query.Where(auditoria => auditoria.IdRegistro == idRegistro.Value);

        if (desde.HasValue)
            query = query.Where(auditoria => auditoria.FechaHora >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(auditoria => auditoria.FechaHora <= hasta.Value);

        return query;
    }
}
