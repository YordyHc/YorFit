using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class CredentialDeliveryRepository(ApplicationDbContext context) : ICredentialDeliveryRepository
{
    public async Task Agregar(CredentialDelivery envio)
    {
        context.CredentialDeliveries.Add(envio);
        await context.SaveChangesAsync();
    }

    public async Task<CredentialDelivery?> ObtenerPorId(Guid id)
    {
        return await context.CredentialDeliveries.FirstOrDefaultAsync(envio => envio.Id == id);
    }

    public async Task<List<CredentialDelivery>> ObtenerFiltrado(
        Guid? idUsuario,
        string? estado,
        int omitir,
        int tomar)
    {
        var query = context.CredentialDeliveries.AsNoTracking();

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

    public async Task Actualizar(CredentialDelivery envio)
    {
        context.CredentialDeliveries.Update(envio);
        await context.SaveChangesAsync();
    }
}
