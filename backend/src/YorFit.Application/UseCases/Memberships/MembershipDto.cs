namespace YorFit.Application.UseCases.Memberships;

public sealed record AppliedMembershipPromotionDto(
    Guid IdPromocion,
    decimal DescuentoAplicado,
    string Moneda);

public sealed record MembershipDto(
    Guid Id,
    Guid IdSocio,
    Guid IdPlan,
    Guid? IdMembresiaAnterior,
    DateOnly FechaCompra,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    decimal PrecioBase,
    decimal DescuentoTotal,
    decimal PrecioFinal,
    string Moneda,
    string Estado,
    IReadOnlyList<AppliedMembershipPromotionDto> Promociones);
