using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class BranchTests
{
    [Theory]
    [InlineData("America/Lima")]
    [InlineData("Pacific/Auckland")]
    [InlineData("Etc/UTC")]
    public void Crear_ConZonaIanaValida_GuardaZonaNormalizada(string zonaHoraria)
    {
        var branch = Branch.Crear(
            "Sede central",
            "CENTRAL",
            $" {zonaHoraria} ",
            Address.Crear("Calle 1", null, "Distrito", "Provincia", null, "Pais"),
            Phone.Crear("999999999", "+51"));

        Assert.Equal(zonaHoraria, branch.ZonaHoraria);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Pacific Standard Time")]
    [InlineData("Mars/Olympus_Mons")]
    public void Crear_ConZonaHorariaNoIana_LanzaExcepcion(string zonaHoraria)
    {
        Assert.Throws<BusinessRuleException>(() => Branch.Crear(
            "Sede central",
            "CENTRAL",
            zonaHoraria,
            Address.Crear("Calle 1", null, "Distrito", "Provincia", null, "Pais"),
            Phone.Crear("999999999", "+51")));
    }

    [Fact]
    public void Actualizar_ConZonaHorariaInvalida_NoModificaLaSede()
    {
        var branch = Branch.Crear(
            "Sede central",
            "CENTRAL",
            "America/Lima",
            Address.Crear("Calle 1", null, "Distrito", "Provincia", null, "Pais"),
            Phone.Crear("999999999", "+51"));

        Assert.Throws<BusinessRuleException>(() => branch.Actualizar(
            "Sede norte",
            "NORTE",
            "Pacific Standard Time",
            Address.Crear("Calle 2", null, "Distrito 2", "Provincia 2", null, "Pais"),
            Phone.Crear("988888888", "+51")));

        Assert.Equal("Sede central", branch.Nombre);
        Assert.Equal("CENTRAL", branch.Codigo);
        Assert.Equal("America/Lima", branch.ZonaHoraria);
    }

    [Fact]
    public void ObtenerFechaLocal_UsaLaZonaHorariaDeLaSede()
    {
        var branch = Branch.Crear(
            "Sede de Los Ángeles",
            "LA",
            "America/Los_Angeles",
            Address.Crear("Street 1", null, "District", "California", null, "United States"),
            Phone.Crear("5551234567", "+1"));

        var instant = new DateTimeOffset(2026, 3, 8, 7, 30, 0, TimeSpan.Zero);

        Assert.Equal(new DateOnly(2026, 3, 7), branch.ObtenerFechaLocal(instant));
    }

    [Fact]
    public void ObtenerHoraLocal_ConservaHoraYOffsetDeLaSede()
    {
        var branch = Branch.Crear(
            "Sede de Los Ángeles",
            "LA",
            "America/Los_Angeles",
            Address.Crear("Street 1", null, "District", "California", null, "United States"),
            Phone.Crear("5551234567", "+1"));

        var local = branch.ObtenerHoraLocal(
            new DateTimeOffset(2026, 3, 8, 10, 30, 0, TimeSpan.Zero));

        Assert.Equal(new DateTimeOffset(2026, 3, 8, 3, 30, 0, TimeSpan.FromHours(-7)), local);
    }
}
