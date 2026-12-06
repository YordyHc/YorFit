using YorFit.Domain.Entities;
using YorFit.Application.UseCases.Members.Queries.ListMembers;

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
    Task<List<ListMemberDTO>> ObtenerListado(string? codigoSocio, bool? estado);
    Task Eliminar(Member member);
}
