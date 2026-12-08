using Microsoft.EntityFrameworkCore;
using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Members.Queries.ListMembers;
using YorFit.Application.Utilities;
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
        => await AplicarFiltros(codigoSocio, idPersona, estado).ToListAsync();

    public Task<PagedResult<Member>> ObtenerFiltradoPaginado(
        string? codigoSocio,
        Guid? idPersona,
        bool? estado,
        int offset,
        int pageSize) =>
        AplicarFiltros(codigoSocio, idPersona, estado)
            .OrderBy(member => member.CodigoSocio)
            .ThenBy(member => member.Id)
            .ToPagedResultAsync(offset, pageSize);

    private IQueryable<Member> AplicarFiltros(
        string? codigoSocio,
        Guid? idPersona,
        bool? estado)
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

        return query;
    }

    public async Task<List<ListMemberDTO>> ObtenerListado(string? codigoSocio, bool? estado)
        => await ObtenerListadoCompleto(codigoSocio, estado);

    public async Task<PagedResult<ListMemberDTO>> ObtenerListadoPaginado(
        string? codigoSocio,
        bool? estado,
        int offset,
        int pageSize)
    {
        var allItems = await ObtenerListadoCompleto(codigoSocio, estado);
        return new PagedResult<ListMemberDTO>(
            allItems.Skip(offset).Take(pageSize).ToList(),
            allItems.Count);
    }

    private async Task<List<ListMemberDTO>> ObtenerListadoCompleto(
        string? codigoSocio,
        bool? estado)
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
                MemberId = member.Id,
                member.CodigoSocio,
                member.FechaIngreso,
                EstadoSocio = member.Estado,
                person.Nombres,
                person.Apellidos,
                person.FechaNacimiento,
                membership.FechaCompra,
                membership.FechaInicio,
                membership.FechaFin,
                EstadoMembresia = membership.Estado,
                branch.ZonaHoraria
            };

        if (!string.IsNullOrWhiteSpace(codigoSocio))
        {
            var filtro = codigoSocio.Trim();
            query = query.Where(item => item.CodigoSocio.Contains(filtro));
        }

        if (estado.HasValue)
            query = query.Where(item => item.EstadoSocio == estado.Value);

        var candidates = await query.ToListAsync();

        return candidates
            .Where(item =>
            {
                var fechaLocal = Branch.ObtenerFechaLocal(instanteUtc, item.ZonaHoraria);
                return item.FechaInicio <= fechaLocal &&
                       fechaLocal <= item.FechaFin;
            })
            .GroupBy(item => item.MemberId)
            .Select(group =>
            {
                var item = group
                    .OrderByDescending(candidate => candidate.FechaCompra)
                    .ThenByDescending(candidate => candidate.FechaInicio)
                    .First();

                return new ListMemberDTO(
                    item.MemberId,
                    item.CodigoSocio,
                    item.FechaIngreso,
                    item.EstadoSocio,
                    new ListMemberPersonDTO(
                        item.Nombres,
                        item.Apellidos,
                        item.FechaNacimiento),
                    new ListMemberMembershipDTO(
                        item.FechaInicio,
                        item.FechaFin,
                        item.EstadoMembresia));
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
