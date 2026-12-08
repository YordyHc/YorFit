using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Testcontainers.PostgreSql;
using YorFit.Api.DTOs;
using YorFit.Application.UseCases.Roles.Queries.GetRoleById;
using YorFit.Domain.Entities;

namespace YorFit.Tests;

public class RolesPostgresApiTests
{
    // Comprueba que un rol creado por POST persiste y se recupera por GET en PostgreSQL.
    [Fact]
    public async Task Post_YGet_ConservaElRolEnPostgres()
    {
        await using var postgres = new PostgreSqlBuilder("postgres:16-alpine")
            .WithDatabase("yorfit_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await postgres.StartAsync();

        await using var factory = new PostgresApiFactory(postgres.GetConnectionString());
        using var cliente = factory.CreateClient();
        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", factory.CrearToken(RoleNames.Administrador));

        await factory.ApplyMigrationsAsync();

        var respuestaCreacion = await cliente.PostAsJsonAsync("/api/roles", new
        {
            Nombre = "Entrenador",
            Descripcion = "Acceso al entrenamiento"
        });

        Assert.Equal(HttpStatusCode.Created, respuestaCreacion.StatusCode);

        var creationEnvelope =
            await respuestaCreacion.Content.ReadFromJsonAsync<ApiResponse<Guid>>();
        Assert.NotNull(creationEnvelope);
        Assert.True(creationEnvelope.Success);
        var id = creationEnvelope.Data;
        var respuestaLectura = await cliente.GetAsync($"/api/roles/{id}");

        Assert.Equal(HttpStatusCode.OK, respuestaLectura.StatusCode);

        var responseEnvelope =
            await respuestaLectura.Content.ReadFromJsonAsync<ApiResponse<RoleDetailDTO>>();
        Assert.NotNull(responseEnvelope);
        Assert.True(responseEnvelope.Success);
        var rol = responseEnvelope.Data;
        Assert.NotNull(rol);
        Assert.Equal(id, rol.Id);
        Assert.Equal("Entrenador", rol.Nombre);
        Assert.Equal("Acceso al entrenamiento", rol.Descripcion);
        Assert.True(rol.Estado);
    }
}