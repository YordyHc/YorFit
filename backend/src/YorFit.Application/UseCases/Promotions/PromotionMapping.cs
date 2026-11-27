using YorFit.Application.Contracts;

namespace YorFit.Application.UseCases.Promotions;

internal static class PromotionMapping
{
    public static PromotionDto ToDto(PromotionWithPlans item) =>
        new(
            item.Promotion.Id,
            item.Promotion.IdSede,
            item.Promotion.Nombre,
            item.Promotion.TipoDescuento,
            item.Promotion.ValorDescuento,
            item.Promotion.MonedaDescuento,
            item.Promotion.FechaInicio,
            item.Promotion.FechaFin,
            item.Promotion.Estado,
            item.Promotion.CreadoPor,
            item.IdPlanes);
}
