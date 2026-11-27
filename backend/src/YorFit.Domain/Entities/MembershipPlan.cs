using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Domain.Entities;

public class MembershipPlan
{
    public const string UnidadDias = "DIAS";
    public const string UnidadSemanas = "SEMANAS";
    public const string UnidadMeses = "MESES";
    public const string EstadoActivo = "ACTIVO";
    public const string EstadoInactivo = "INACTIVO";

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid IdSede { get; private set; }
    public string Nombre { get; private set; } = default!;
    public int DuracionValor { get; private set; }
    public string UnidadDuracion { get; private set; } = default!;
    public Money Precio { get; private set; } = default!;
    public string Estado { get; private set; } = EstadoActivo;

    public static MembershipPlan Crear(
        Guid idSede,
        string nombre,
        int duracionValor,
        string unidadDuracion,
        Money precio)
    {
        ValidarIdSede(idSede);
        ValidarNombre(nombre);
        ValidarDuracion(duracionValor, unidadDuracion);
        ValidarPrecio(precio);

        return new MembershipPlan
        {
            IdSede = idSede,
            Nombre = nombre.Trim(),
            DuracionValor = duracionValor,
            UnidadDuracion = NormalizarUnidad(unidadDuracion),
            Precio = precio
        };
    }

    public void Actualizar(string nombre, int duracionValor, string unidadDuracion, Money precio)
    {
        ValidarNombre(nombre);
        ValidarDuracion(duracionValor, unidadDuracion);
        ValidarPrecio(precio);

        Nombre = nombre.Trim();
        DuracionValor = duracionValor;
        UnidadDuracion = NormalizarUnidad(unidadDuracion);
        Precio = precio;
    }

    public DateOnly CalcularFechaFin(DateOnly fechaInicio)
    {
        if (fechaInicio == default)
            throw new BusinessRuleException("La fecha de inicio de la membresía es requerida.");

        try
        {
            return UnidadDuracion switch
            {
                UnidadDias => fechaInicio.AddDays(DuracionValor - 1),
                UnidadSemanas => fechaInicio.AddDays(checked(DuracionValor * 7 - 1)),
                UnidadMeses => new DateOnly(fechaInicio.Year, fechaInicio.Month, 1)
                    .AddMonths(DuracionValor)
                    .AddDays(fechaInicio.Day - 1),
                _ => throw new BusinessRuleException("La unidad de duración del plan no es válida.")
            };
        }
        catch (ArgumentOutOfRangeException)
        {
            throw new BusinessRuleException("La duración del plan genera una fecha fuera del rango permitido.");
        }
        catch (OverflowException)
        {
            throw new BusinessRuleException("La duración del plan excede el rango permitido.");
        }
    }

    public void Activar() => Estado = EstadoActivo;
    public void Desactivar() => Estado = EstadoInactivo;

    private static void ValidarIdSede(Guid idSede)
    {
        if (idSede == Guid.Empty)
            throw new BusinessRuleException("La sede del plan es requerida.");
    }

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
            throw new BusinessRuleException("El nombre del plan es requerido.");

        if (nombre.Trim().Length > 100)
            throw new BusinessRuleException("El nombre del plan no puede exceder los 100 caracteres.");
    }

    private static void ValidarDuracion(int duracionValor, string unidadDuracion)
    {
        if (duracionValor <= 0)
            throw new BusinessRuleException("La duración del plan debe ser mayor que cero.");

        NormalizarUnidad(unidadDuracion);
    }

    private static void ValidarPrecio(Money precio)
    {
        if (precio is null)
            throw new BusinessRuleException("El precio del plan es requerido.");

        if (precio.Amount > 9_999_999_999.99m || decimal.Round(precio.Amount, 2) != precio.Amount)
            throw new BusinessRuleException("El precio debe ser no negativo y tener como máximo dos decimales.");
    }

    private static string NormalizarUnidad(string unidadDuracion)
    {
        if (string.IsNullOrWhiteSpace(unidadDuracion))
            throw new BusinessRuleException("La unidad de duración del plan es requerida.");

        var unidadNormalizada = unidadDuracion.Trim().ToUpperInvariant();
        if (unidadNormalizada is not (UnidadDias or UnidadSemanas or UnidadMeses))
            throw new BusinessRuleException("La unidad de duración debe ser DIAS, SEMANAS o MESES.");

        return unidadNormalizada;
    }
}
