using NodaTime;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Domain.Entities;
public class Branch
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public string Nombre { get; private set; } = default!;
    public string Codigo { get; private set; } = default!;
    public string ZonaHoraria { get; private set; } = default!;
    public Address Direccion { get; private set; } = default!;
    public Phone Telefono { get; private set; } = default!;
    public bool Activo { get; private set; } = true;

    public static Branch Crear(
        string nombre,
        string codigo,
        string zonaHoraria,
        Address direccion,
        Phone telefono)
    {
        ValidarNombre(nombre);
        ValidarCodigo(codigo);
        zonaHoraria = ValidarZonaHoraria(zonaHoraria);

        if (direccion is null)
            throw new BusinessRuleException("La dirección de la sede es requerida.");

        if (telefono is null)
            throw new BusinessRuleException("El teléfono de la sede es requerido.");

        return new Branch{
            Nombre = nombre.Trim(),
            Codigo = codigo.Trim(),
            ZonaHoraria = zonaHoraria,
            Direccion = direccion, 
            Telefono = telefono
        };
    }

    public void Actualizar(
        string nombre,
        string codigo,
        string zonaHoraria,
        Address direccion,
        Phone telefono)
    {
        ValidarNombre(nombre);
        ValidarCodigo(codigo);
        zonaHoraria = ValidarZonaHoraria(zonaHoraria);

        Nombre = nombre.Trim();
        Codigo = codigo.Trim();
        ZonaHoraria = zonaHoraria;
        Direccion = direccion;
        Telefono = telefono;
    }

    public void Activar() => Activo = true;
    public void Desactivar() => Activo = false;

    public DateOnly ObtenerFechaLocal(DateTimeOffset instanteUtc) =>
        ObtenerFechaLocal(instanteUtc, ZonaHoraria);

    public DateTimeOffset ObtenerHoraLocal(DateTimeOffset instanteUtc)
    {
        if (instanteUtc == default)
            throw new BusinessRuleException("El instante de ingreso es requerido.");

        var zona = DateTimeZoneProviders.Tzdb[ZonaHoraria];
        var instante = Instant.FromDateTimeOffset(instanteUtc.ToUniversalTime());
        return instante.InZone(zona).ToDateTimeOffset();
    }

    public static DateOnly ObtenerFechaLocal(DateTimeOffset instanteUtc, string zonaHoraria)
    {
        var zona = DateTimeZoneProviders.Tzdb[ValidarZonaHoraria(zonaHoraria)];
        var instante = Instant.FromDateTimeOffset(instanteUtc.ToUniversalTime());
        var fecha = instante.InZone(zona).Date;
        return new DateOnly(fecha.Year, fecha.Month, fecha.Day);
    }

    private static void ValidarNombre(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new BusinessRuleException("El nombre de la sede es requerido.");
        }
        if(nombre.Trim().Length > 100)
        {
            throw new BusinessRuleException("El nombre de la sede no puede exceder los 100 caracteres.");
        }
    }
    private static void ValidarCodigo(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new BusinessRuleException("El código de la sede es requerido.");
        }
        if(codigo.Trim().Length > 10)
        {
            throw new BusinessRuleException("El codigo de la sede no puede exceder los 10 caracteres.");
        }
    }

    private static string ValidarZonaHoraria(string zonaHoraria)
    {
        if (string.IsNullOrWhiteSpace(zonaHoraria))
            throw new BusinessRuleException("La zona horaria de la sede es requerida.");

        var zonaNormalizada = zonaHoraria.Trim();
        if (zonaNormalizada.Length > 100)
            throw new BusinessRuleException("La zona horaria no puede exceder los 100 caracteres.");

        if (DateTimeZoneProviders.Tzdb.GetZoneOrNull(zonaNormalizada) is null)
            throw new BusinessRuleException(
                "La zona horaria debe ser un identificador IANA válido, por ejemplo, America/Lima.");

        return zonaNormalizada;
    }
}