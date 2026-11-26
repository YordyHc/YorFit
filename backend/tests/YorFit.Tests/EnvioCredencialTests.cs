using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;

namespace YorFit.Tests;

public class EnvioCredencialTests
{
    [Fact]
    public void ReintentarEnvioFallido_AumentaIntentosYRegresaAPendiente()
    {
        var envio = EnvioCredencial.Crear(Guid.NewGuid(), EnvioCredencial.CanalCorreo);
        envio.RegistrarIntentoFallido("proveedor_no_disponible");

        envio.IniciarReintento();

        Assert.Equal(2, envio.Intentos);
        Assert.Equal(EnvioCredencial.EstadoPendiente, envio.Estado);
        Assert.Null(envio.CodigoError);
        Assert.Null(envio.FechaEnvio);
    }

    [Fact]
    public void RegistrarResultado_CuandoElIntentoYaNoEstaPendiente_LanzaExcepcion()
    {
        var envio = EnvioCredencial.Crear(Guid.NewGuid(), EnvioCredencial.CanalCorreo);
        envio.RegistrarEnvio();

        Assert.Throws<BusinessRuleException>(
            () => envio.RegistrarIntentoFallido("fallo"));
    }
}
