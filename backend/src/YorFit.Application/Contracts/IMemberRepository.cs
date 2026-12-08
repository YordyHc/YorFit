using YorFit.Domain.Entities;
using YorFit.Application.UseCases.Members.Queries.ListMembers;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public interface IMemberRepository
{
    Task<long> ObtenerSiguienteCodigoSocio();
    Task AgregarRegistroCompleto(
        Person person,
        User user,
        Member member,
        Membership membership,
        IReadOnlyCollection<MembershipPromotion> promotions);
    Task AgregarConMembresia(
        Member member,
        Membership membership,
        IReadOnlyCollection<MembershipPromotion> promotions);
    Task<Member?> ObtenerPorId(Guid id);
    Task<List<Member>> ObtenerFiltrado(string? codigoSocio, Guid? idPersona, bool? estado);
    Task<PagedResult<Member>> ObtenerFiltradoPaginado(
        string? codigoSocio,
        Guid? idPersona,
        bool? estado,
        int offset,
        int pageSize);
    Task<List<ListMemberDTO>> ObtenerListado(string? codigoSocio, bool? estado);
    Task<PagedResult<ListMemberDTO>> ObtenerListadoPaginado(
        string? codigoSocio,
        bool? estado,
        int offset,
        int pageSize);
    Task Eliminar(Member member);
}
