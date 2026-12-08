using YorFit.Domain.Entities;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public interface IMembershipPlanRepository
{
    Task Agregar(MembershipPlan plan);
    Task<MembershipPlan?> ObtenerPorId(Guid id);
    Task<List<MembershipPlan>> ObtenerPorIds(IReadOnlyCollection<Guid> ids);
    Task<List<MembershipPlan>> ObtenerFiltrado(Guid? idSede, string? nombre, string? estado);
    Task<PagedResult<MembershipPlan>> ObtenerFiltradoPaginado(
        Guid? idSede,
        string? nombre,
        string? estado,
        int offset,
        int pageSize);
    Task Actualizar(MembershipPlan plan);
}
