using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;
using YorFit.Api.DTOs;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrador)]
[Route("api/envios-credenciales")]
public class CredentialDeliveriesController(IMediator mediator) : ControllerBase
{
    [HttpGet("filtrado")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CredentialDeliveryDto>>>> GetFiltered(
        Guid? idUsuario,
        string? estado,
        int pagina = 1,
        int tamanoPagina = 50)
    {
        var result = await mediator.Send(new FilterCredentialDeliveriesQuery(
            idUsuario,
            estado,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }
}
