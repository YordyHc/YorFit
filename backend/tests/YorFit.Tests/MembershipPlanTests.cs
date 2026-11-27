using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class MembershipPlanTests
{
    [Fact]
    public void CalcularFechaFin_ConTresMesesDesdeTreintaDeEnero_DevuelveTreintaDeAbril()
    {
        var plan = MembershipPlan.Crear(
            Guid.NewGuid(),
            "Trimestral",
            3,
            MembershipPlan.UnidadMeses,
            Money.Crear(100m, "PEN"));

        var fechaFin = plan.CalcularFechaFin(new DateOnly(2027, 1, 30));

        Assert.Equal(new DateOnly(2027, 4, 30), fechaFin);
    }

    [Fact]
    public void CalcularFechaFin_ConMesQueDesborda_ContinuaEnElMesSiguiente()
    {
        var plan = MembershipPlan.Crear(
            Guid.NewGuid(),
            "Mensual",
            1,
            MembershipPlan.UnidadMeses,
            Money.Crear(100m, "PEN"));

        var fechaFin = plan.CalcularFechaFin(new DateOnly(2027, 1, 31));

        Assert.Equal(new DateOnly(2027, 3, 3), fechaFin);
    }

    [Fact]
    public void CalcularFechaFin_ConCatorceDias_IncluyeLaFechaDeInicio()
    {
        var plan = MembershipPlan.Crear(
            Guid.NewGuid(),
            "Quincenal",
            14,
            MembershipPlan.UnidadDias,
            Money.Crear(50m, "PEN"));

        var fechaFin = plan.CalcularFechaFin(new DateOnly(2027, 1, 1));

        Assert.Equal(new DateOnly(2027, 1, 14), fechaFin);
    }

    [Theory]
    [InlineData(0, MembershipPlan.UnidadDias)]
    [InlineData(1, "HORAS")]
    public void Crear_ConDuracionInvalida_LanzaExcepcion(int duracion, string unidad)
    {
        Assert.Throws<BusinessRuleException>(() =>
            MembershipPlan.Crear(Guid.NewGuid(), "Plan", duracion, unidad, Money.Crear(50m, "PEN")));
    }
}
