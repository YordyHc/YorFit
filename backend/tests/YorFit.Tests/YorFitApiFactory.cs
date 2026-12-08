using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Moq;
using YorFit.Api.Security;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class YorFitApiFactory : WebApplicationFactory<Program>
{
    public Mock<IRoleRepository> RepositorioRoles { get; } = new();
    public Mock<IUserRepository> RepositorioUsuarios { get; } = new();
    public Mock<IMembershipRepository> RepositorioMembresias { get; } = new();
    public Mock<ITokenRevocationRepository> RepositorioRevocacionTokens { get; } = new();
    public Mock<IAuditRepository> RepositorioAuditorias { get; } = new();
    public Mock<ICredentialDeliveryRepository> RepositorioEnviosCredenciales { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Authentication:Jwt:SigningKey"] = "test-only-signing-key-that-is-at-least-32-bytes",
                ["Authentication:Jwt:Issuer"] = "YorFit",
                ["Authentication:Jwt:Audience"] = "YorFit.Client"
            });
        });

        RepositorioRoles
            .Setup(r => r.Existe(It.IsAny<string>()))
            .ReturnsAsync(false);

        RepositorioRoles
            .Setup(r => r.Agregar(It.IsAny<Role>()))
            .Returns(Task.CompletedTask);

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IRoleRepository>();
            services.AddSingleton(RepositorioRoles.Object);
            services.RemoveAll<IUserRepository>();
            services.AddSingleton(RepositorioUsuarios.Object);
            services.RemoveAll<IMembershipRepository>();
            services.AddSingleton(RepositorioMembresias.Object);
            services.RemoveAll<ITokenRevocationRepository>();
            services.AddSingleton(RepositorioRevocacionTokens.Object);
            services.RemoveAll<IAuditRepository>();
            services.AddSingleton(RepositorioAuditorias.Object);
            services.RemoveAll<ICredentialDeliveryRepository>();
            services.AddSingleton(RepositorioEnviosCredenciales.Object);
        });
    }

    public string CrearToken(string nombreRol)
    {
        var role = Role.Crear(nombreRol, "Rol de pruebas");
        var user = User.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            role.Id,
            "usuario-prueba",
            Email.Crear("usuario@yorfit.test"),
            "hash-de-prueba",
            false);
        return Services.GetRequiredService<JwtTokenService>().CreateToken(user, role).Token;
    }
}