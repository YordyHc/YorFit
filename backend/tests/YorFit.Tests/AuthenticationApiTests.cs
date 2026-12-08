using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using YorFit.Api.DTOs.Authentication;
using YorFit.Api.DTOs;
using YorFit.Api.Security;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Tests;

public class AuthenticationApiTests
{
    [Fact]
    public async Task Login_ConCredencialesValidas_EmiteTokenQueAutorizaAccionesDeAdministrador()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        const string email = "admin@yorfit.test";
        const string password = "ClaveSegura-2026!";
        var role = Role.Crear(RoleNames.Administrador, "Acceso completo");
        var hasher = factory.Services.GetRequiredService<IPasswordHasher<string>>();
        var user = User.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            role.Id,
            "admin",
            Email.Crear(email),
            hasher.HashPassword(email, password),
            false);

        factory.RepositorioUsuarios
            .Setup(repository => repository.ObtenerPorEmail(email))
            .ReturnsAsync(user);
        factory.RepositorioRoles
            .Setup(repository => repository.ObtenerPorId(role.Id))
            .ReturnsAsync(role);

        var login = await cliente.PostAsJsonAsync("/api/auth/login", new { Email = email, Password = password });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var loginEnvelope = await login.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDTO>>();
        Assert.NotNull(loginEnvelope);
        Assert.True(loginEnvelope.Success);
        var token = Assert.IsType<LoginResponseDTO>(loginEnvelope.Data);
        Assert.Equal("Bearer", token.TokenType);
        Assert.Equal(RoleNames.Administrador, token.Role);

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(token.TokenType, token.AccessToken);
        var createRole = await cliente.PostAsJsonAsync("/api/roles", new
        {
            Nombre = "Auditor",
            Descripcion = "Consulta de auditorías"
        });

        Assert.Equal(HttpStatusCode.Created, createRole.StatusCode);
    }

    [Fact]
    public async Task Login_ConPasswordIncorrecta_RespondeUnauthorized()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        const string email = "admin@yorfit.test";
        var role = Role.Crear(RoleNames.Administrador, "Acceso completo");
        var hasher = factory.Services.GetRequiredService<IPasswordHasher<string>>();
        var user = User.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            role.Id,
            "admin",
            Email.Crear(email),
            hasher.HashPassword(email, "ClaveSegura-2026!"),
            false);

        factory.RepositorioUsuarios
            .Setup(repository => repository.ObtenerPorEmail(email))
            .ReturnsAsync(user);

        var response = await cliente.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = "incorrecta"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<JsonElement?>>();
        Assert.NotNull(envelope);
        Assert.False(envelope.Success);
        Assert.Equal(
            "Credenciales inválidas.",
            envelope.Data!.Value.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Login_SocioSinMembresiaVigente_RespondeUnauthorized()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        const string email = "socio@yorfit.test";
        const string password = "ClaveSegura-2026!";
        var role = Role.Crear(RoleNames.Socio, "Acceso de socio");
        var hasher = factory.Services.GetRequiredService<IPasswordHasher<string>>();
        var user = User.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            role.Id,
            "socio",
            Email.Crear(email),
            hasher.HashPassword(email, password),
            false);

        factory.RepositorioUsuarios
            .Setup(repository => repository.ObtenerPorEmail(email))
            .ReturnsAsync(user);
        factory.RepositorioRoles
            .Setup(repository => repository.ObtenerPorId(role.Id))
            .ReturnsAsync(role);
        factory.RepositorioMembresias
            .Setup(repository => repository.TieneMembresiaVigentePorPersona(
                user.IdPersona,
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var response = await cliente.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = password
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task SolicitudDeSocioAutenticado_RechazaTokenCuandoVenceMembresia()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        const string email = "socio@yorfit.test";
        const string password = "ClaveSegura-2026!";
        var role = Role.Crear(RoleNames.Socio, "Acceso de socio");
        var hasher = factory.Services.GetRequiredService<IPasswordHasher<string>>();
        var user = User.Crear(
            Guid.NewGuid(),
            Guid.NewGuid(),
            role.Id,
            "socio",
            Email.Crear(email),
            hasher.HashPassword(email, password),
            false);
        var tieneMembresiaVigente = true;

        factory.RepositorioUsuarios
            .Setup(repository => repository.ObtenerPorEmail(email))
            .ReturnsAsync(user);
        factory.RepositorioUsuarios
            .Setup(repository => repository.ObtenerPorId(user.Id))
            .ReturnsAsync(user);
        factory.RepositorioRoles
            .Setup(repository => repository.ObtenerPorId(role.Id))
            .ReturnsAsync(role);
        factory.RepositorioMembresias
            .Setup(repository => repository.TieneMembresiaVigentePorPersona(
                user.IdPersona,
                It.IsAny<DateTimeOffset>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(() => tieneMembresiaVigente);

        var login = await cliente.PostAsJsonAsync("/api/auth/login", new
        {
            Email = email,
            Password = password
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);
        var loginEnvelope = await login.Content.ReadFromJsonAsync<ApiResponse<LoginResponseDTO>>();
        Assert.NotNull(loginEnvelope);
        var token = Assert.IsType<LoginResponseDTO>(loginEnvelope.Data);
        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(token.TokenType, token.AccessToken);

        tieneMembresiaVigente = false;
        var response = await cliente.GetAsync("/api/roles/filtrado");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<JsonElement?>>();
        Assert.NotNull(envelope);
        Assert.False(envelope.Success);
    }

    [Fact]
    public async Task Logout_RevocaElTokenYRechazaPeticionesPosteriores()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        var tokensRevocados = new HashSet<string>();

        factory.RepositorioRevocacionTokens
            .Setup(repository => repository.IsRevokedAsync(It.IsAny<string>()))
            .ReturnsAsync((string tokenId) => tokensRevocados.Contains(tokenId));
        factory.RepositorioRevocacionTokens
            .Setup(repository => repository.RevokeAsync(
                It.IsAny<string>(),
                It.IsAny<DateTimeOffset>()))
            .Callback<string, DateTimeOffset>((tokenId, _) => tokensRevocados.Add(tokenId))
            .Returns(Task.CompletedTask);

        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            factory.CrearToken(RoleNames.Administrador));

        var logout = await cliente.PostAsync("/api/auth/logout", content: null);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

        var protectedRequest = await cliente.GetAsync("/api/roles/filtrado");
        Assert.Equal(HttpStatusCode.Unauthorized, protectedRequest.StatusCode);
    }

    [Fact]
    public async Task EndpointsPrivados_RechazanSolicitudesAnonimasYRolesSinPermiso()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        var request = new
        {
            Nombre = "Auditor",
            Descripcion = "Consulta de auditorías"
        };

        var anonymousResponse = await cliente.PostAsJsonAsync("/api/roles", request);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
        var unauthorizedEnvelope =
            await anonymousResponse.Content.ReadFromJsonAsync<ApiResponse<JsonElement?>>();
        Assert.NotNull(unauthorizedEnvelope);
        Assert.False(unauthorizedEnvelope.Success);
        Assert.False(string.IsNullOrWhiteSpace(
            unauthorizedEnvelope.Data!.Value.GetProperty("message").GetString()));

        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            factory.CrearToken(RoleNames.Entrenador));

        var trainerResponse = await cliente.PostAsJsonAsync("/api/roles", request);
        Assert.Equal(HttpStatusCode.Forbidden, trainerResponse.StatusCode);
        var forbiddenEnvelope =
            await trainerResponse.Content.ReadFromJsonAsync<ApiResponse<JsonElement?>>();
        Assert.NotNull(forbiddenEnvelope);
        Assert.False(forbiddenEnvelope.Success);
        Assert.False(string.IsNullOrWhiteSpace(
            forbiddenEnvelope.Data!.Value.GetProperty("message").GetString()));

        var publicCatalogResponse = await cliente.GetAsync("/api/planes-membresia/filtrado");
        Assert.Equal(HttpStatusCode.Forbidden, publicCatalogResponse.StatusCode);
    }
}
