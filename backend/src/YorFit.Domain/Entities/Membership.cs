using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Domain.Entities;

public class Membership
{
    public const string EstadoPendiente = "PENDIENTE";
    public const string EstadoActiva = "ACTIVA";
    public const string EstadoVencida = "VENCIDA";
    public const string EstadoCancelada = "CANCELADA";

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid IdSocio { get; private set; }
    public Guid IdPlan { get; private set; }
    public Guid? IdMembresiaAnterior { get; private set; }
    public DateOnly FechaCompra { get; private set; }
    public DateOnly FechaInicio { get; private set; }
    public DateOnly FechaFin { get; private set; }
    public Money PrecioBase { get; private set; } = default!;
    public Money DescuentoTotal { get; private set; } = default!;
    public Money PrecioFinal { get; private set; } = default!;
    public string Estado { get; private set; } = EstadoPendiente;

    public static Membership Crear(
        Guid idSocio,
        MembershipPlan plan,
        Guid? idMembresiaAnterior,
        DateOnly fechaCompra,
        DateOnly fechaInicio)
    {
        if (idSocio == Guid.Empty)
            throw new BusinessRuleException("El socio de la membresía es requerido.");

        if (plan is null)
            throw new BusinessRuleException("El plan de la membresía es requerido.");

        if (idMembresiaAnterior == Guid.Empty)
            throw new BusinessRuleException("La membresía anterior no puede tener un identificador vacío.");

        if (plan.Estado != MembershipPlan.EstadoActivo)
            throw new BusinessRuleException("No se puede crear una membresía con un plan inactivo.");

        if (fechaInicio == default)
            throw new BusinessRuleException("La fecha de inicio de la membresía es requerida.");

        if (fechaCompra == default)
            throw new BusinessRuleException("La fecha de compra de la membresía es requerida.");

        return new Membership
        {
            IdSocio = idSocio,
            IdPlan = plan.Id,
            IdMembresiaAnterior = idMembresiaAnterior,
            FechaCompra = fechaCompra,
            FechaInicio = fechaInicio,
            FechaFin = plan.CalcularFechaFin(fechaInicio),
            PrecioBase = Money.Crear(plan.Precio.Amount, plan.Precio.Currency),
            DescuentoTotal = Money.Crear(0, plan.Precio.Currency),
            PrecioFinal = Money.Crear(plan.Precio.Amount, plan.Precio.Currency)
        };
    }

    public void AplicarDescuento(Money importe)
    {
        ValidarImporte(importe);

        ValidarMoneda(importe);
        if (importe.Amount <= 0)
            throw new BusinessRuleException("El descuento aplicado debe ser mayor que cero.");

        if (DescuentoTotal.Amount + importe.Amount > PrecioBase.Amount)
            throw new BusinessRuleException("El descuento total no puede superar el precio base.");

        var descuentoTotal = DescuentoTotal.Amount + importe.Amount;
        DescuentoTotal = Money.Crear(descuentoTotal, PrecioBase.Currency);
        PrecioFinal = Money.Crear(PrecioBase.Amount - descuentoTotal, PrecioBase.Currency);
    }

    public void QuitarDescuento(Money importe)
    {
        ValidarImporte(importe);
        ValidarMoneda(importe);

        if (importe.Amount <= 0 || importe.Amount > DescuentoTotal.Amount)
            throw new BusinessRuleException("El importe a quitar debe estar entre cero y el descuento total aplicado.");

        var descuentoTotal = DescuentoTotal.Amount - importe.Amount;
        DescuentoTotal = Money.Crear(descuentoTotal, PrecioBase.Currency);
        PrecioFinal = Money.Crear(PrecioBase.Amount - descuentoTotal, PrecioBase.Currency);
    }

    public void Activar()
    {
        if (Estado != EstadoPendiente)
            throw new BusinessRuleException("Solo se pueden activar membresías pendientes.");

        Estado = EstadoActiva;
    }

    public void MarcarVencida()
    {
        if (Estado != EstadoActiva)
            throw new BusinessRuleException("Solo se pueden vencer membresías activas.");

        Estado = EstadoVencida;
    }

    public void Cancelar()
    {
        if (Estado is EstadoVencida or EstadoCancelada)
            throw new BusinessRuleException("La membresía ya no se puede cancelar.");

        Estado = EstadoCancelada;
    }

    private static void ValidarImporte(Money importe)
    {
        if (importe is null)
            throw new BusinessRuleException("El importe del descuento es requerido.");

        if (importe.Amount < 0 || importe.Amount > 9_999_999_999.99m ||
            decimal.Round(importe.Amount, 2) != importe.Amount)
            throw new BusinessRuleException("El descuento debe ser no negativo y tener como máximo dos decimales.");
    }

    private void ValidarMoneda(Money importe)
    {
        if (!string.Equals(importe.Currency, PrecioBase.Currency, StringComparison.Ordinal))
            throw new BusinessRuleException("La moneda del descuento debe coincidir con la moneda del precio base.");
    }
}
