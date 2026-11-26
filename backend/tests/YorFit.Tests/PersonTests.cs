using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class PersonTests
{
    [Fact]
    public void Crear_ConFechaNacimientoValida_PreservaLaFecha()
    {
        var fechaNacimiento = new DateOnly(1990, 1, 15);

        var persona = Person.Crear(
            "Ana",
            "García",
            IdentityDocument.Crear(IdentityDocumentType.Dni, "12345678"),
            Phone.Crear("987654321"),
            Address.Crear("Av. Principal 123", null, "Miraflores", "Lima", null, "Perú"),
            fechaNacimiento);

        Assert.Equal(fechaNacimiento, persona.FechaNacimiento);
    }

    [Fact]
    public void Crear_ConFechaNacimientoFutura_LanzaExcepcion()
    {
        var fechaFutura = DateOnly.FromDateTime(DateTime.Today).AddDays(1);

        Assert.Throws<BusinessRuleException>(() => Person.Crear(
            "Ana",
            "García",
            IdentityDocument.Crear(IdentityDocumentType.Dni, "12345678"),
            Phone.Crear("987654321"),
            Address.Crear("Av. Principal 123", null, "Miraflores", "Lima", null, "Perú"),
            fechaFutura));
    }
}
