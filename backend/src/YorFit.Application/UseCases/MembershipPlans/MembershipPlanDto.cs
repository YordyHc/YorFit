namespace YorFit.Application.UseCases.MembershipPlans;

public sealed record MembershipPlanDto(
    Guid Id,
    Guid IdSede,
    string Nombre,
    int DuracionValor,
    string UnidadDuracion,
    decimal Precio,
    string Moneda,
    string Estado);
