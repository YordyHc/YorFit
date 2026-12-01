using YorFit.Domain.Entities;

namespace YorFit.Application.Contracts;

public sealed record MembershipWithPromotions(
    Membership Membership,
    IReadOnlyList<MembershipPromotion> Promociones);

public interface IMembershipRepository
{
    Task Agregar(Membership membership, IReadOnlyCollection<MembershipPromotion> promociones);
    Task<MembershipWithPromotions?> ObtenerPorId(Guid id);
    Task<List<MembershipWithPromotions>> ObtenerHistorial(Guid idSocio, string? estado);
    Task<bool> TieneMembresiaVigentePorPersona(
        Guid idPersona,
        DateTimeOffset instanteUtc,
        CancellationToken cancellationToken);
    Task Actualizar(Membership membership);
    Task<int> VencerMembresiasVencidas(DateTimeOffset instanteUtc, CancellationToken cancellationToken);
}
