using YorFit.Application.Utilities;
using YorFit.Domain.Exceptions;

namespace YorFit.Tests;

public class PaginationRulesTests
{
    [Fact]
    public void GetOffset_CalculaElDesplazamientoDeLaPagina()
    {
        Assert.Equal(40, PaginationRules.GetOffset(3, 20));
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 2)]
    public void GetOffset_RechazaPaginacionFueraDeRango(int page, int pageSize)
    {
        Assert.Throws<BusinessRuleException>(() => PaginationRules.GetOffset(page, pageSize));
    }
}
