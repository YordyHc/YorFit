using Moq;
using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Members.Queries.ListMembers;

namespace YorFit.Tests;

public class ListMembersUseCaseTests
{
    [Fact]
    public async Task Handle_EnviaLosFiltrosAlRepositorio()
    {
        var expected = new List<ListMemberDTO>();
        var repository = new Mock<IMemberRepository>();
        repository
            .Setup(item => item.ObtenerListado("SOC-100", true))
            .ReturnsAsync(expected);
        var useCase = new ListMembersUseCase(repository.Object);

        var result = await useCase.Handle(new ListMembersQuery("SOC-100", true));

        Assert.Same(expected, result);
        repository.Verify(item => item.ObtenerListado("SOC-100", true), Times.Once);
    }
}
