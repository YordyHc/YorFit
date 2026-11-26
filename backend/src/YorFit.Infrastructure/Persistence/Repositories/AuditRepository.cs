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
        var query = context.Audits.AsNoTracking();

        if (idUsuario.HasValue)
            query = query.Where(auditoria => auditoria.IdUsuario == idUsuario.Value);

        if (!string.IsNullOrWhiteSpace(entidad))
        {
            var filtro = entidad.Trim();
            query = query.Where(auditoria => auditoria.Entidad == filtro);
        }

        if (idRegistro.HasValue)
            query = query.Where(auditoria => auditoria.IdRegistro == idRegistro.Value);

        if (desde.HasValue)
            query = query.Where(auditoria => auditoria.FechaHora >= desde.Value);

        if (hasta.HasValue)
            query = query.Where(auditoria => auditoria.FechaHora <= hasta.Value);

        return await query
            .OrderByDescending(auditoria => auditoria.FechaHora)
            .Skip(omitir)
            .Take(tomar)
            .ToListAsync();
    }
}
