using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Domain.Entities;

public class Promotion
{
    public const string TipoPorcentaje = "PORCENTAJE";
    public const string TipoMontoFijo = "MONTO_FIJO";
    public const string EstadoActivo = "ACTIVO";
    public const string EstadoInactivo = "INACTIVO";

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid IdSede { get; private set; }
    public string Nombre { get; private set; } = default!;
    public string TipoDescuento { get; private set; } = default!;
    public decimal ValorDescuento { get; private set; }
    public string? MonedaDescuento { get; private set; }
    public Money? MontoFijo => TipoDescuento == TipoMontoFijo
        ? Money.Crear(ValorDescuento, MonedaDescuento!)
        : null;
    public DateOnly FechaInicio { get; private set; }
    public DateOnly FechaFin { get; private set; }
    public string Estado { get; private set; } = EstadoActivo;
    public Guid CreadoPor { get; private set; }

    public static Promotion CrearPorcentaje(
        Guid idSede,
        string nombre,
        decimal porcentaje,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid creadoPor)
    {
        ValidarId(idSede, "La sede");
        ValidarId(creadoPor, "El usuario creador");
        ValidarNombre(nombre);
        ValidarValorPorcentual(porcentaje);
        ValidarVigencia(fechaInicio, fechaFin);

        return new Promotion
        {
            IdSede = idSede,
            Nombre = nombre.Trim(),
            TipoDescuento = TipoPorcentaje,
            ValorDescuento = porcentaje,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            CreadoPor = creadoPor
        };
    }

    public static Promotion CrearMontoFijo(
        Guid idSede,
        string nombre,
        Money monto,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid creadoPor)
    {
        ValidarId(idSede, "La sede");
        ValidarId(creadoPor, "El usuario creador");
        ValidarNombre(nombre);
        ValidarMontoFijo(monto);
        ValidarVigencia(fechaInicio, fechaFin);

        return new Promotion
        {
            IdSede = idSede,
            Nombre = nombre.Trim(),
            TipoDescuento = TipoMontoFijo,
            ValorDescuento = monto.Amount,
            MonedaDescuento = monto.Currency,
            FechaInicio = fechaInicio,
            FechaFin = fechaFin,
            CreadoPor = creadoPor
        };
    }

    public void ActualizarPorcentaje(
        string nombre,
        decimal porcentaje,
        DateOnly fechaInicio,
        DateOnly fechaFin)
    {
        ValidarNombre(nombre);
        ValidarValorPorcentual(porcentaje);
        ValidarVigencia(fechaInicio, fechaFin);

        Nombre = nombre.Trim();
        TipoDescuento = TipoPorcentaje;
        ValorDescuento = porcentaje;
        MonedaDescuento = null;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }

    public void ActualizarMontoFijo(
        string nombre,
        Money monto,
        DateOnly fechaInicio,
        DateOnly fechaFin)
    {
        ValidarNombre(nombre);
        ValidarMontoFijo(monto);
        ValidarVigencia(fechaInicio, fechaFin);

        Nombre = nombre.Trim();
        TipoDescuento = TipoMontoFijo;
        ValorDescuento = monto.Amount;
        MonedaDescuento = monto.Currency;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
    }

    public bool EstaVigente(DateOnly fecha) =>
        Estado == EstadoActivo && fecha >= FechaInicio && fecha <= FechaFin;

    public Money CalcularDescuento(Money precioBase)
    {
        if (precioBase is null)
            throw new BusinessRuleException("El precio base es requerido para calcular el descuento.");

        if (TipoDescuento == TipoMontoFijo)
        {
            var monto = MontoFijo!;
            if (!string.Equals(monto.Currency, precioBase.Currency, StringComparison.Ordinal))
                throw new BusinessRuleException("La moneda de la promoción debe coincidir con la moneda del plan.");

            return Money.Crear(monto.Amount, monto.Currency);
        }

        var importe = decimal.Round(
            precioBase.Amount * ValorDescuento / 100m,
            2,
            MidpointRounding.AwayFromZero);

        return Money.Crear(importe, precioBase.Currency);
    }

    public void Activar() => Estado = EstadoActivo;
    public void Desactivar() => Estado = EstadoInactivo;

    private static void ValidarId(Guid id, string campo)
    {
        if (id == Guid.Empty)
            throw new BusinessRuleException($"{campo} es requerido.");
    }

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new BusinessRuleException("El nombre de la promoción es requerido.");

        if (nombre.Trim().Length > 100)
            throw new BusinessRuleException("El nombre de la promoción no puede exceder los 100 caracteres.");
    }

    private static void ValidarValorPorcentual(decimal porcentaje)
    {
        if (porcentaje <= 0 || porcentaje > 100 || decimal.Round(porcentaje, 2) != porcentaje)
            throw new BusinessRuleException("El descuento porcentual debe ser mayor que cero y no exceder el 100%.");
    }

    private static void ValidarMontoFijo(Money monto)
    {
        if (monto is null)
            throw new BusinessRuleException("El importe fijo de la promoción es requerido.");

        if (monto.Amount <= 0 || monto.Amount > 9_999_999_999.99m ||
            decimal.Round(monto.Amount, 2) != monto.Amount)
            throw new BusinessRuleException("El importe fijo debe ser positivo y tener como máximo dos decimales.");
    }

    private static void ValidarVigencia(DateOnly fechaInicio, DateOnly fechaFin)
    {
        if (fechaInicio == default || fechaFin == default)
            throw new BusinessRuleException("Las fechas de vigencia de la promoción son requeridas.");

        if (fechaFin < fechaInicio)
            throw new BusinessRuleException("La fecha fin de la promoción no puede ser anterior a la fecha inicio.");
    }
}
