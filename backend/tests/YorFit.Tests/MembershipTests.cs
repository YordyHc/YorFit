using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class MembershipTests
{
    [Fact]
    public void Crear_ConPlanActivo_CopiaPrecioYVigenciaDelPlan()
    {
        var plan = MembershipPlan.Crear(
            Guid.NewGuid(),
            "Trimestral",
            3,
            MembershipPlan.UnidadMeses,
            Money.Crear(120m, "PEN"));

        var membresia = Membership.Crear(
            Guid.NewGuid(),
            plan,
            null,
            new DateOnly(2027, 1, 1),
            new DateOnly(2027, 1, 30));

        plan.Actualizar("Trimestral", 3, MembershipPlan.UnidadMeses, Money.Crear(150m, "PEN"));

        Assert.Equal(new DateOnly(2027, 4, 30), membresia.FechaFin);
        Assert.Equal(new DateOnly(2027, 1, 1), membresia.FechaCompra);
        Assert.Equal(120m, membresia.PrecioBase.Amount);
        Assert.Equal(Membership.EstadoPendiente, membresia.Estado);
    }

    [Fact]
    public void AplicarDescuento_AcumuladoNoPuedeSuperarPrecioBase()
    {
        var plan = MembershipPlan.Crear(
            Guid.NewGuid(),
            "Mensual",
            1,
            MembershipPlan.UnidadMeses,
            Money.Crear(100m, "PEN"));
        var membresia = Membership.Crear(
            Guid.NewGuid(),
            plan,
            null,
            new DateOnly(2027, 1, 1),
            new DateOnly(2027, 1, 1));

        membresia.AplicarDescuento(Money.Crear(30m, "PEN"));
        membresia.AplicarDescuento(Money.Crear(70m, "PEN"));

        Assert.Equal(100m, membresia.DescuentoTotal.Amount);
        Assert.Equal(0m, membresia.PrecioFinal.Amount);
        Assert.Throws<BusinessRuleException>(() => membresia.AplicarDescuento(Money.Crear(0.01m, "PEN")));
    }

    [Fact]
    public void AplicarDescuento_ConOtraMoneda_LanzaExcepcionSinModificarImportes()
    {
        var plan = MembershipPlan.Crear(
            Guid.NewGuid(),
            "Mensual",
            1,
            MembershipPlan.UnidadMeses,
            Money.Crear(100m, "PEN"));
        var membresia = Membership.Crear(
            Guid.NewGuid(),
            plan,
            null,
            new DateOnly(2027, 1, 1),
            new DateOnly(2027, 1, 1));

        Assert.Throws<BusinessRuleException>(() =>
            membresia.AplicarDescuento(Money.Crear(20m, "USD")));

        Assert.Equal(0m, membresia.DescuentoTotal.Amount);
        Assert.Equal(100m, membresia.PrecioFinal.Amount);
    }
}
