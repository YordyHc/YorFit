using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Members.Queries.ListMembers;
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

    public async Task<List<ListMemberDTO>> ObtenerListado(string? codigoSocio, bool? estado)
    {
        var instanteUtc = DateTimeOffset.UtcNow;
        var query =
            from member in context.Members.AsNoTracking()
            join person in context.Persons.AsNoTracking()
                on member.IdPersona equals person.Id
            join membership in context.Memberships.AsNoTracking()
                on member.Id equals membership.IdSocio
            join plan in context.MembershipPlans.AsNoTracking()
                on membership.IdPlan equals plan.Id
            join branch in context.Branchs.AsNoTracking()
                on plan.IdSede equals branch.Id
            where membership.Estado == Membership.EstadoActiva
            select new
            {
                Member = member,
                Person = person,
                Membership = membership,
                branch.ZonaHoraria
            };

        if (!string.IsNullOrWhiteSpace(codigoSocio))
        {
            var filtro = codigoSocio.Trim();
            query = query.Where(item => item.Member.CodigoSocio.Contains(filtro));
        }

        if (estado.HasValue)
            query = query.Where(item => item.Member.Estado == estado.Value);

        var candidates = await query.ToListAsync();

        return candidates
            .Where(item =>
            {
                var fechaLocal = Branch.ObtenerFechaLocal(instanteUtc, item.ZonaHoraria);
                return item.Membership.FechaInicio <= fechaLocal &&
                       fechaLocal <= item.Membership.FechaFin;
            })
            .GroupBy(item => item.Member.Id)
            .Select(group =>
            {
                var item = group
                    .OrderByDescending(candidate => candidate.Membership.FechaCompra)
                    .ThenByDescending(candidate => candidate.Membership.FechaInicio)
                    .First();

                return new ListMemberDTO(
                    item.Member.Id,
                    item.Member.CodigoSocio,
                    item.Member.FechaIngreso,
                    item.Member.Estado,
                    new ListMemberPersonDTO(
                        item.Person.Id,
                        item.Person.Nombres,
                        item.Person.Apellidos,
                        item.Person.DocumentoIdentidad.Tipo,
                        item.Person.DocumentoIdentidad.Numero,
                        item.Person.Telefono.CodigoPais,
                        item.Person.Telefono.NumeroNacional,
                        item.Person.Direccion.LineaDireccion1,
                        item.Person.Direccion.LineaDireccion2,
                        item.Person.Direccion.Distrito,
                        item.Person.Direccion.Provincia,
                        item.Person.Direccion.Referencia,
                        item.Person.Direccion.Pais,
                        item.Person.FechaNacimiento,
                        item.Person.Activo),
                    new ListMemberMembershipDTO(
                        item.Membership.Id,
                        item.Membership.IdPlan,
                        item.Membership.IdMembresiaAnterior,
                        item.Membership.FechaCompra,
                        item.Membership.FechaInicio,
                        item.Membership.FechaFin,
                        item.Membership.PrecioBase.Amount,
                        item.Membership.DescuentoTotal.Amount,
                        item.Membership.PrecioFinal.Amount,
                        item.Membership.PrecioFinal.Currency,
                        item.Membership.Estado));
            })
            .OrderBy(item => item.CodigoSocio)
            .ToList();
    }

    public async Task Eliminar(Member member)
    {
        context.Members.Remove(member);
        await context.SaveChangesAsync();
    }
}
