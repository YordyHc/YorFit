using System.Net;
using System.Text.Json;
using YorFit.Domain.Exceptions;

namespace YorFit.Domain.Entities;

public class Auditoria
{
    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid? IdUsuario { get; private set; }
    public string Accion { get; private set; } = default!;
    public string Entidad { get; private set; } = default!;
    public Guid? IdRegistro { get; private set; }
    public string? Detalle { get; private set; }
    public DateTimeOffset FechaHora { get; private set; }
    public IPAddress? DireccionIp { get; private set; }

    public static Auditoria Registrar(
        Guid? idUsuario,
        string accion,
        string entidad,
        Guid? idRegistro,
        string? detalle,
        IPAddress? direccionIp)
    {
        ValidarTexto(accion, "La acción", 80);
        ValidarTexto(entidad, "La entidad", 80);
        ValidarDetalle(detalle);

        if (idUsuario == Guid.Empty)
            throw new BusinessRuleException("El usuario de auditoría no puede tener un identificador vacío.");

        if (idRegistro == Guid.Empty)
            throw new BusinessRuleException("El registro de auditoría no puede tener un identificador vacío.");

        return new Auditoria
        {
            IdUsuario = idUsuario,
            Accion = accion.Trim(),
            Entidad = entidad.Trim(),
            IdRegistro = idRegistro,
            Detalle = detalle?.Trim(),
            FechaHora = DateTimeOffset.UtcNow,
            DireccionIp = direccionIp
        };
    }

    private static void ValidarTexto(string valor, string campo, int longitudMaxima)
    {
        if (string.IsNullOrWhiteSpace(valor))
            throw new BusinessRuleException($"{campo} es requerida.");

        if (valor.Trim().Length > longitudMaxima)
            throw new BusinessRuleException($"{campo} no puede exceder los {longitudMaxima} caracteres.");
    }

    private static void ValidarDetalle(string? detalle)
    {
        if (detalle is null)
            return;

        try
        {
            using var documento = JsonDocument.Parse(detalle);
        }
        catch (JsonException)
        {
            throw new BusinessRuleException("El detalle de auditoría debe contener JSON válido.");
        }
    }
}
