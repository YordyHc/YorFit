using YorFit.Domain.Exceptions;

namespace YorFit.Domain.Entities;

public class CredentialDelivery
{
    public const string CanalCorreo = "CORREO";
    public const string CanalSms = "SMS";
    public const string CanalWhatsapp = "WHATSAPP";

    public const string EstadoPendiente = "PENDIENTE";
    public const string EstadoEnviado = "ENVIADO";
    public const string EstadoFallido = "FALLIDO";

    public Guid Id { get; private set; } = Guid.CreateVersion7();
    public Guid IdUsuario { get; private set; }
    public string Canal { get; private set; } = default!;
    public string Estado { get; private set; } = default!;
    public int Intentos { get; private set; }
    public DateTimeOffset FechaIntento { get; private set; }
    public DateTimeOffset? FechaEnvio { get; private set; }
    public string? CodigoError { get; private set; }

    public static CredentialDelivery Crear(Guid idUsuario, string canal)
    {
        if (idUsuario == Guid.Empty)
            throw new BusinessRuleException("El usuario es requerido.");

        ValidarCanal(canal);

        return new CredentialDelivery
        {
            IdUsuario = idUsuario,
            Canal = canal.Trim().ToUpperInvariant(),
            Estado = EstadoPendiente,
            Intentos = 1,
            FechaIntento = DateTimeOffset.UtcNow
        };
    }

    public void RegistrarEnvio()
    {
        ValidarIntentoPendiente();
        Estado = EstadoEnviado;
        FechaEnvio = DateTimeOffset.UtcNow;
        CodigoError = null;
    }

    public void RegistrarIntentoFallido(string codigoError)
    {
        ValidarIntentoPendiente();

        if (string.IsNullOrWhiteSpace(codigoError))
            throw new BusinessRuleException("El código de error es requerido.");

        if (codigoError.Trim().Length > 100)
            throw new BusinessRuleException("El código de error no puede exceder los 100 caracteres.");

        Estado = EstadoFallido;
        CodigoError = codigoError.Trim();
    }

    public void IniciarReintento()
    {
        if (Estado != EstadoFallido)
            throw new BusinessRuleException("Solo se pueden reintentar envíos fallidos.");

        Intentos++;
        Estado = EstadoPendiente;
        FechaIntento = DateTimeOffset.UtcNow;
        FechaEnvio = null;
        CodigoError = null;
    }

    private void ValidarIntentoPendiente()
    {
        if (Estado != EstadoPendiente)
            throw new BusinessRuleException("El envío no tiene un intento pendiente de resultado.");
    }

    private static void ValidarCanal(string canal)
    {
        if (string.IsNullOrWhiteSpace(canal))
            throw new BusinessRuleException("El canal de envío es requerido.");

        var canalNormalizado = canal.Trim().ToUpperInvariant();
        if (canalNormalizado is not (CanalCorreo or CanalSms or CanalWhatsapp))
            throw new BusinessRuleException("El canal de envío no es válido.");

        if (canalNormalizado.Length > 15)
            throw new BusinessRuleException("El canal de envío no puede exceder los 15 caracteres.");
    }
}
