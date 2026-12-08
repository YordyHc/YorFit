using Moq;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Members.Queries.FilterMembers;
using YorFit.Domain.Entities;

namespace YorFit.Tests;

public class FilterMembersUseCaseTests
{
    [Fact]
    public async Task Handle_IncluyeFechaIngresoEnLosSociosFiltrados()
    {
        var fechaIngreso = new DateTimeOffset(2026, 12, 1, 15, 30, 0, TimeSpan.Zero);
        var member = Member.Crear(Guid.NewGuid(), "100", fechaIngreso);
        var repository = new Mock<IMemberRepository>();
        repository
            .Setup(item => item.ObtenerFiltradoPaginado(null, null, null, 0, 50))
            .ReturnsAsync(new PagedResult<Member>(new List<Member> { member }, 1));
        var useCase = new FilterMembersUseCase(repository.Object);

        var result = await useCase.Handle(new FilterMembersQuery(null, null, null));

        var filteredMember = Assert.Single(result.Items);
        Assert.Equal(fechaIngreso, filteredMember.FechaIngreso);
    }
}
