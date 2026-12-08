using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Application.UseCases.Audits.Queries.FilterAudits;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;
using YorFit.Api.DTOs;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrador)]
[Route("api/auditorias")]
public class AuditsController(IMediator mediator) : ControllerBase
{
    [HttpGet("filtrado")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AuditDto>>>> GetFiltered(
        Guid? idUsuario,
        string? entidad,
        Guid? idRegistro,
        DateTimeOffset? desde,
        DateTimeOffset? hasta,
        int pagina = 1,
        int tamanoPagina = 50)
    {
        var result = await mediator.Send(new FilterAuditsQuery(
            idUsuario,
            entidad,
            idRegistro,
            desde,
            hasta,
            pagina,
            tamanoPagina));
        return Ok(CrearRespuestaPaginada(result, pagina, tamanoPagina));
    }

    private static ApiResponse<IReadOnlyList<T>> CrearRespuestaPaginada<T>(
        PagedResult<T> result,
        int pagina,
        int tamanoPagina) =>
        new(
            true,
            result.Items,
            new PaginationMetadata(
                pagina,
                tamanoPagina,
                result.TotalCount,
                (int)Math.Ceiling(result.TotalCount / (double)tamanoPagina)));
}
