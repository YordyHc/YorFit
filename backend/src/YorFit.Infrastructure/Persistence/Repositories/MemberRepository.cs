using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure.Persistence.Repositories;

internal class MemberRepository(ApplicationDbContext context) : IMemberRepository
{
    public async Task<long> ObtenerSiguienteCodigoSocio()
    {
        return await context.Database
            .SqlQueryRaw<long>("SELECT nextval('\"MemberCodeSequence\"') AS \"Value\"")
            .SingleAsync();
    }

    public async Task AgregarRegistroCompleto(
        Person person,
        User user,
        Member member,
        Membership membership,
        IReadOnlyCollection<MembershipPromotion> promotions)
    {
        context.Add(person);
        context.Add(user);
        context.Add(member);
        context.Add(membership);
        context.AddRange(promotions);
        await context.SaveChangesAsync();
    }

    public async Task AgregarConMembresia(
        Member member,
        Membership membership,
        IReadOnlyCollection<MembershipPromotion> promotions)
    {
        context.Add(member);
        context.Add(membership);
        context.AddRange(promotions);
        await context.SaveChangesAsync();
    }

    public async Task<Member?> ObtenerPorId(Guid id)
    {
        return await context.Members.FirstOrDefaultAsync(member => member.Id == id);
    }

    public async Task<List<Member>> ObtenerFiltrado(string? codigoSocio, Guid? idPersona, bool? estado)
    {
        var query = context.Members.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(codigoSocio))
        {
            var filtro = codigoSocio.Trim();
            query = query.Where(member => member.CodigoSocio.Contains(filtro));
        }

        if (idPersona.HasValue)
            query = query.Where(member => member.IdPersona == idPersona.Value);

        if (estado.HasValue)
            query = query.Where(member => member.Estado == estado.Value);

        return await query.ToListAsync();
    }

    public async Task Eliminar(Member member)
    {
        context.Members.Remove(member);
        await context.SaveChangesAsync();
    }
}
