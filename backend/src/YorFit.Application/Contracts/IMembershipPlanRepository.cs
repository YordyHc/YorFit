using YorFit.Domain.Entities;

namespace YorFit.Application.Contracts;

public interface IMembershipPlanRepository
{
    Task Agregar(MembershipPlan plan);
    Task<MembershipPlan?> ObtenerPorId(Guid id);
    Task<List<MembershipPlan>> ObtenerPorIds(IReadOnlyCollection<Guid> ids);
    Task<List<MembershipPlan>> ObtenerFiltrado(Guid? idSede, string? nombre, string? estado);
    Task Actualizar(MembershipPlan plan);
}
