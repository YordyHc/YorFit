using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;

namespace YorFit.Tests;

public class CredentialDeliveryTests
{
    [Fact]
    public void ReintentarEnvioFallido_AumentaIntentosYRegresaAPendiente()
    {
        var envio = CredentialDelivery.Crear(Guid.NewGuid(), CredentialDelivery.CanalCorreo);
        envio.RegistrarIntentoFallido("proveedor_no_disponible");

        envio.IniciarReintento();

        Assert.Equal(2, envio.Intentos);
        Assert.Equal(CredentialDelivery.EstadoPendiente, envio.Estado);
        Assert.Null(envio.CodigoError);
        Assert.Null(envio.FechaEnvio);
    }

    [Fact]
    public void RegistrarResultado_CuandoElIntentoYaNoEstaPendiente_LanzaExcepcion()
    {
        var envio = CredentialDelivery.Crear(Guid.NewGuid(), CredentialDelivery.CanalCorreo);
        envio.RegistrarEnvio();

        Assert.Throws<BusinessRuleException>(
            () => envio.RegistrarIntentoFallido("fallo"));
    }
}
