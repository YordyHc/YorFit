using YorFit.Application.Contracts;
using YorFit.Application.Exceptions;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Promotions;

internal static class PromotionCommandFactory
{
    public static Promotion Crear(
        Guid idSede,
        string nombre,
        string tipoDescuento,
        decimal valorDescuento,
        string? monedaDescuento,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid creadoPor)
    {
        var tipo = NormalizarTipo(tipoDescuento);
        if (tipo == Promotion.TipoPorcentaje)
        {
            if (!string.IsNullOrWhiteSpace(monedaDescuento))
                throw new BusinessRuleException("Un descuento porcentual no debe incluir moneda.");

            return Promotion.CrearPorcentaje(
                idSede, nombre, valorDescuento, fechaInicio, fechaFin, creadoPor);
        }

        if (string.IsNullOrWhiteSpace(monedaDescuento))
            throw new BusinessRuleException("La moneda es requerida para un descuento de monto fijo.");

        return Promotion.CrearMontoFijo(
            idSede,
            nombre,
            Money.Crear(valorDescuento, monedaDescuento),
            fechaInicio,
            fechaFin,
            creadoPor);
    }

    public static void Actualizar(
        Promotion promotion,
        string nombre,
        string tipoDescuento,
        decimal valorDescuento,
        string? monedaDescuento,
        DateOnly fechaInicio,
        DateOnly fechaFin)
    {
        var tipo = NormalizarTipo(tipoDescuento);
        if (tipo == Promotion.TipoPorcentaje)
        {
            if (!string.IsNullOrWhiteSpace(monedaDescuento))
                throw new BusinessRuleException("Un descuento porcentual no debe incluir moneda.");

            promotion.ActualizarPorcentaje(nombre, valorDescuento, fechaInicio, fechaFin);
            return;
        }

        if (string.IsNullOrWhiteSpace(monedaDescuento))
            throw new BusinessRuleException("La moneda es requerida para un descuento de monto fijo.");

        promotion.ActualizarMontoFijo(
            nombre,
            Money.Crear(valorDescuento, monedaDescuento),
            fechaInicio,
            fechaFin);
    }

    public static async Task<IReadOnlyCollection<PromotionPlan>> CrearEnlacesPlanes(
        Promotion promotion,
        IReadOnlyCollection<Guid>? idPlanes,
        IMembershipPlanRepository planRepository)
    {
        if (idPlanes is null || idPlanes.Count == 0)
            throw new BusinessRuleException("Debe seleccionarse al menos un plan para la promoción.");

        if (idPlanes.Any(id => id == Guid.Empty))
            throw new BusinessRuleException("La selección contiene un identificador de plan vacío.");

        if (idPlanes.Distinct().Count() != idPlanes.Count)
            throw new BusinessRuleException("No se puede asociar el mismo plan más de una vez.");

        var planes = await planRepository.ObtenerPorIds(idPlanes);
        if (planes.Count != idPlanes.Count)
            throw new NotFoundException();

        return planes
            .Select(plan => PromotionPlan.Crear(promotion, plan))
            .ToArray();
    }

    private static string NormalizarTipo(string tipoDescuento)
    {
        if (string.IsNullOrWhiteSpace(tipoDescuento))
            throw new BusinessRuleException("El tipo de descuento es requerido.");

        var tipo = tipoDescuento.Trim().ToUpperInvariant();
        if (tipo is not (Promotion.TipoPorcentaje or Promotion.TipoMontoFijo))
            throw new BusinessRuleException("El tipo de descuento debe ser PORCENTAJE o MONTO_FIJO.");

        return tipo;
    }
}
