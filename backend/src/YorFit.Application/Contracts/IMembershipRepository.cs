using YorFit.Domain.Entities;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public sealed record MembershipWithPromotions(
    Membership Membership,
    IReadOnlyList<MembershipPromotion> Promociones);

public interface IMembershipRepository
{
    Task Agregar(Membership membership, IReadOnlyCollection<MembershipPromotion> promociones);
    Task<MembershipWithPromotions?> ObtenerPorId(Guid id);
    Task<List<MembershipWithPromotions>> ObtenerHistorial(Guid idSocio, string? estado);
    Task<PagedResult<MembershipWithPromotions>> ObtenerHistorialPaginado(
        Guid idSocio,
        string? estado,
        int offset,
        int pageSize);
    Task<bool> TieneMembresiaVigentePorPersona(
        Guid idPersona,
        DateTimeOffset instanteUtc,
        CancellationToken cancellationToken);
    Task Actualizar(Membership membership);
    Task<int> VencerMembresiasVencidas(DateTimeOffset instanteUtc, CancellationToken cancellationToken);
}
