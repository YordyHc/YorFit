using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using YorFit.Api.DTOs;
using YorFit.Application.UseCases.Audits.Queries.FilterAudits;
using YorFit.Domain.Entities;

namespace YorFit.Tests;

public class ApiResponseTests
{
    [Fact]
    public async Task GetAudits_IncluyeMetadatosDePaginacionEnLaEnvoltura()
    {
        await using var factory = new YorFitApiFactory();
        using var cliente = factory.CreateClient();
        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", factory.CrearToken(RoleNames.Administrador));
        factory.RepositorioAuditorias
            .Setup(repository => repository.ContarFiltrado(null, null, null, null, null))
            .ReturnsAsync(45);
        factory.RepositorioAuditorias
            .Setup(repository => repository.ObtenerFiltrado(null, null, null, null, null, 20, 20))
            .ReturnsAsync(new List<Audit>());

        var response = await cliente.GetAsync("/api/auditorias/filtrado?pagina=2&tamanoPagina=20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var envelope = await response.Content.ReadFromJsonAsync<ApiResponse<AuditDto[]>>();
        Assert.NotNull(envelope);
        Assert.True(envelope.Success);
        Assert.Empty(envelope.Data!);
        Assert.Equal(new PaginationMetadata(2, 20, 45, 3), envelope.Pagination);
    }
}
