using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class EnvioCredencialRepository(ApplicationDbContext context) : IEnvioCredencialRepository
{
    public async Task Agregar(EnvioCredencial envio)
    {
        context.EnviosCredenciales.Add(envio);
        await context.SaveChangesAsync();
    }

    public async Task<EnvioCredencial?> ObtenerPorId(Guid id)
    {
        return await context.EnviosCredenciales.FirstOrDefaultAsync(envio => envio.Id == id);
    }

    public async Task<List<EnvioCredencial>> ObtenerFiltrado(
        Guid? idUsuario,
        string? estado,
        int omitir,
        int tomar)
    {
        var query = context.EnviosCredenciales.AsNoTracking();

        if (idUsuario.HasValue)
            query = query.Where(envio => envio.IdUsuario == idUsuario.Value);

        if (!string.IsNullOrWhiteSpace(estado))
        {
            var filtro = estado.Trim().ToUpperInvariant();
            query = query.Where(envio => envio.Estado == filtro);
        }

        return await query
            .OrderByDescending(envio => envio.FechaIntento)
            .Skip(omitir)
            .Take(tomar)
            .ToListAsync();
    }

    public async Task Actualizar(EnvioCredencial envio)
    {
        context.EnviosCredenciales.Update(envio);
        await context.SaveChangesAsync();
    }
}
