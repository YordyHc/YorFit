using Moq;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;
using YorFit.Infrastructure;

namespace YorFit.Tests;

public class RoleSeederTests
{
    [Fact]
    public async Task SeedRolesAsync_CreaRolesInicialesUnaSolaVez()
    {
        var rolesExistentes = new HashSet<string>(StringComparer.Ordinal);
        var repository = new Mock<IRoleRepository>();
        repository
            .Setup(item => item.Existe(It.IsAny<string>()))
            .ReturnsAsync((string nombre) => rolesExistentes.Contains(nombre));
        repository
            .Setup(item => item.Agregar(It.IsAny<Role>()))
            .Callback<Role>(role => rolesExistentes.Add(role.Nombre))
            .Returns(Task.CompletedTask);

        await RoleSeeder.SeedRolesAsync(repository.Object);
        await RoleSeeder.SeedRolesAsync(repository.Object);

        Assert.Equal(
            new[]
            {
                RoleNames.Administrador,
                RoleNames.Recepcionista,
                RoleNames.Entrenador,
                RoleNames.Socio
            }.OrderBy(nombre => nombre),
            rolesExistentes.OrderBy(nombre => nombre));
        repository.Verify(item => item.Agregar(It.IsAny<Role>()), Times.Exactly(4));
    }
}
