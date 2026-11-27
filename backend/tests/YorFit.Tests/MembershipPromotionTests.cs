using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class MembershipPromotionTests
{
    [Fact]
    public void Crear_ConOtraMonedaQueLaMembresia_LanzaExcepcion()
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
            MembershipPromotion.Crear(membresia, Guid.NewGuid(), Money.Crear(10m, "USD")));
    }

    [Fact]
    public void Crear_ConDescuentoValido_GuardaMonedaYRelacion()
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

        var aplicacion = MembershipPromotion.Crear(
            membresia,
            Guid.NewGuid(),
            Money.Crear(15m, "PEN"));

        Assert.Equal(membresia.Id, aplicacion.IdMembresia);
        Assert.Equal(15m, aplicacion.DescuentoAplicado.Amount);
        Assert.Equal("PEN", aplicacion.DescuentoAplicado.Currency);
    }
}
