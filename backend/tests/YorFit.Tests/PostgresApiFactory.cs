using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YorFit.Api.Security;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;
using YorFit.Infrastructure.Persistence;

namespace YorFit.Tests;

public sealed class PostgresApiFactory(string connectionString) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
                ["Authentication:Jwt:SigningKey"] = "test-only-signing-key-that-is-at-least-32-bytes",
                ["Authentication:Jwt:Issuer"] = "YorFit",
                ["Authentication:Jwt:Audience"] = "YorFit.Client"
            });
        });
    }

    public async Task ApplyMigrationsAsync()
    {
        await using var scope = Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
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