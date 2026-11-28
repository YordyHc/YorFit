using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Application.UseCases.CredentialDeliveries.Queries.FilterCredentialDeliveries;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrador)]
[Route("api/envios-credenciales")]
public class CredentialDeliveriesController(IMediator mediator) : ControllerBase
{
    [HttpGet("filtrado")]
    public async Task<ActionResult<List<CredentialDeliveryDto>>> GetFiltered(
        Guid? idUsuario,
        string? estado,
        int pagina = 1,
        int tamanoPagina = 50)
    {
        return await mediator.Send(new FilterCredentialDeliveriesQuery(
            idUsuario,
            estado,
            pagina,
            tamanoPagina));
    }
}
