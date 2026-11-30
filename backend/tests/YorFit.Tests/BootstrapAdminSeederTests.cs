using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using YorFit.Api.Security;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Tests;

public class BootstrapAdminSeederTests
{
    [Fact]
    public async Task SeedBootstrapAdminAsync_ReutilizaPersonaYSedeSiFallaLaCreacionDelUsuario()
    {
        var administrator = Role.Crear(RoleNames.Administrador, "Acceso completo");
        var roles = new Mock<IRoleRepository>();
        roles.Setup(repository => repository.ObtenerPorNombre(RoleNames.Administrador))
            .ReturnsAsync(administrator);

        var users = new Mock<IUserRepository>();
        var adminExists = false;
        var failFirstUserInsert = true;
        User? createdUser = null;
        users.Setup(repository => repository.ExistePorRol(administrator.Id))
            .ReturnsAsync(() => adminExists);
        users.Setup(repository => repository.ObtenerPorEmail(It.IsAny<string>()))
            .ReturnsAsync((User?)null);
        users.Setup(repository => repository.Agregar(It.IsAny<User>()))
            .Callback<User>(user =>
            {
                createdUser = user;
                if (failFirstUserInsert)
                {
                    failFirstUserInsert = false;
                    throw new InvalidOperationException("Simulated user insert failure");
                }

                adminExists = true;
            })
            .Returns(Task.CompletedTask);

        var branchRecords = new List<Branch>();
        var branches = new Mock<IBranchRepository>();
        branches.Setup(repository => repository.ObtenerFiltrado(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<bool?>()))
            .Returns(() => Task.FromResult(branchRecords.ToList()));
        branches.Setup(repository => repository.Agregar(It.IsAny<Branch>()))
            .Callback<Branch>(branch => branchRecords.Add(branch))
            .Returns(Task.CompletedTask);

        var personRecords = new List<Person>();
        var persons = new Mock<IPersonRepository>();
        persons.Setup(repository => repository.ObtenerFiltrado(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<bool?>()))
            .Returns(() => Task.FromResult(personRecords.ToList()));
        persons.Setup(repository => repository.Agregar(It.IsAny<Person>()))
            .Callback<Person>(person => personRecords.Add(person))
            .Returns(Task.CompletedTask);

        var services = new ServiceCollection();
        services.AddSingleton<IRoleRepository>(roles.Object);
        services.AddSingleton<IUserRepository>(users.Object);
        services.AddSingleton<IBranchRepository>(branches.Object);
        services.AddSingleton<IPersonRepository>(persons.Object);
        services.AddSingleton<IPasswordHasher<string>, PasswordHasher<string>>();
        services.AddSingleton<IConfiguration>(CreateConfiguration());
        await using var provider = services.BuildServiceProvider();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => BootstrapAdminSeeder.SeedBootstrapAdminAsync(provider));
        await BootstrapAdminSeeder.SeedBootstrapAdminAsync(provider);

        Assert.NotNull(createdUser);
        Assert.Equal(administrator.Id, createdUser.IdRol);
        Assert.Equal(branchRecords.Single().Id, createdUser.IdSede);
        Assert.Equal(personRecords.Single().Id, createdUser.IdPersona);
        Assert.Equal("Sede principal", branchRecords.Single().Nombre);
        Assert.Equal("Ana", personRecords.Single().Nombres);
        Assert.Equal("admin@example.com", createdUser.Email.Valor);
        Assert.Equal(PasswordVerificationResult.Success,
            provider.GetRequiredService<IPasswordHasher<string>>().VerifyHashedPassword(
                createdUser.Email.Valor,
                createdUser.PasswordHash,
                "LongEnough-Password1"));
        branches.Verify(repository => repository.Agregar(It.IsAny<Branch>()), Times.Once);
        persons.Verify(repository => repository.Agregar(It.IsAny<Person>()), Times.Once);
        users.Verify(repository => repository.Agregar(It.IsAny<User>()), Times.Exactly(2));
    }

    private static IConfiguration CreateConfiguration() =>
        new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["BootstrapAdmin:Email"] = "admin@example.com",
                ["BootstrapAdmin:Password"] = "LongEnough-Password1",
                ["BootstrapAdmin:NombreUsuario"] = "admin",
                ["BootstrapAdmin:Persona:Nombres"] = "Ana",
                ["BootstrapAdmin:Persona:Apellidos"] = "García",
                ["BootstrapAdmin:Persona:TipoDocumento"] = "Dni",
                ["BootstrapAdmin:Persona:NumeroDocumento"] = "12345678",
                ["BootstrapAdmin:Persona:FechaNacimiento"] = "1988-04-15",
                ["BootstrapAdmin:Persona:Telefono:CodigoPais"] = "+51",
                ["BootstrapAdmin:Persona:Telefono:NumeroNacional"] = "987654321",
                ["BootstrapAdmin:Persona:Direccion:Linea1"] = "Av. Principal 123",
                ["BootstrapAdmin:Persona:Direccion:Distrito"] = "Miraflores",
                ["BootstrapAdmin:Persona:Direccion:Provincia"] = "Lima",
                ["BootstrapAdmin:Persona:Direccion:Pais"] = "Perú",
                ["BootstrapAdmin:Sede:Nombre"] = "Sede principal",
                ["BootstrapAdmin:Sede:Codigo"] = "PRINCIPAL",
                ["BootstrapAdmin:Sede:ZonaHoraria"] = "America/Lima",
                ["BootstrapAdmin:Sede:Telefono:CodigoPais"] = "+51",
                ["BootstrapAdmin:Sede:Telefono:NumeroNacional"] = "987654322",
                ["BootstrapAdmin:Sede:Direccion:Linea1"] = "Av. Central 456",
                ["BootstrapAdmin:Sede:Direccion:Distrito"] = "Miraflores",
                ["BootstrapAdmin:Sede:Direccion:Provincia"] = "Lima",
                ["BootstrapAdmin:Sede:Direccion:Pais"] = "Perú"
            })
            .Build();
}
