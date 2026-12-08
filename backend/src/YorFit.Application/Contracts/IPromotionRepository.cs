using YorFit.Domain.Entities;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public sealed record PromotionWithPlans(Promotion Promotion, IReadOnlyList<Guid> IdPlanes);

public interface IPromotionRepository
{
    Task Agregar(Promotion promotion, IReadOnlyCollection<PromotionPlan> planes);
    Task<PromotionWithPlans?> ObtenerPorId(Guid id);
    Task<List<PromotionWithPlans>> ObtenerFiltrado(
        Guid? idSede,
        string? nombre,
        string? estado,
        DateOnly? vigenteEn);
    Task<PagedResult<PromotionWithPlans>> ObtenerFiltradoPaginado(
        Guid? idSede,
        string? nombre,
        string? estado,
        DateOnly? vigenteEn,
        int offset,
        int pageSize);
    Task Actualizar(Promotion promotion);
    Task Actualizar(Promotion promotion, IReadOnlyCollection<PromotionPlan> planes);
}
