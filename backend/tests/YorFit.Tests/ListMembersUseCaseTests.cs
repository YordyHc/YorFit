using Moq;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Members.Queries.ListMembers;

namespace YorFit.Tests;

public class ListMembersUseCaseTests
{
    [Fact]
    public async Task Handle_EnviaFiltrosYPaginacionAlRepositorio()
    {
        var expected = new List<ListMemberDTO>();
        var repository = new Mock<IMemberRepository>();
        repository
            .Setup(item => item.ObtenerListadoPaginado("SOC-100", true, 40, 20))
            .ReturnsAsync(new PagedResult<ListMemberDTO>(expected, 91));
        var useCase = new ListMembersUseCase(repository.Object);

        var result = await useCase.Handle(new ListMembersQuery("SOC-100", true, 3, 20));

        Assert.Same(expected, result.Items);
        Assert.Equal(91, result.TotalCount);
        repository.Verify(item => item.ObtenerListadoPaginado("SOC-100", true, 40, 20), Times.Once);
    }
}
