using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Api.DTOs.Promotions;
using YorFit.Api.DTOs;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Promotions;
using YorFit.Application.UseCases.Promotions.Commands.ChangePromotionStatus;
using YorFit.Application.UseCases.Promotions.Commands.CreatePromotion;
using YorFit.Application.UseCases.Promotions.Commands.UpdatePromotion;
using YorFit.Application.UseCases.Promotions.Queries.FilterPromotions;
using YorFit.Application.UseCases.Promotions.Queries.GetPromotionById;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrador)]
[Route("api/promociones")]
public sealed class PromotionsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PromotionDto>> Get(Guid id) =>
        await mediator.Send(new GetPromotionByIdQuery(id));

    [HttpGet("filtrado")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PromotionDto>>>> GetFiltered(
        Guid? idSede,
        string? nombre,
        string? estado,
        DateOnly? vigenteEn,
        int pagina = 1,
        int tamanoPagina = PaginationRules.DefaultPageSize)
    {
        var result = await mediator.Send(new FilterPromotionsQuery(
            idSede,
            nombre,
            estado,
            vigenteEn,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreatePromotionDTO model)
    {
        var id = await mediator.Send(new CreatePromotionCommand(
            model.IdSede,
            model.Nombre,
            model.TipoDescuento,
            model.ValorDescuento,
            model.MonedaDescuento,
            model.FechaInicio,
            model.FechaFin,
            model.CreadoPor,
            model.IdPlanes));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePromotionDTO model)
    {
        await mediator.Send(new UpdatePromotionCommand(
            id,
            model.Nombre,
            model.TipoDescuento,
            model.ValorDescuento,
            model.MonedaDescuento,
            model.FechaInicio,
            model.FechaFin,
            model.IdPlanes));

        return NoContent();
    }

    [HttpPatch("{id:guid}/estado")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangePromotionStatusDTO? model)
    {
        if (model?.Activo is not bool active)
            return BadRequest("El campo Activo es requerido.");

        await mediator.Send(new ChangePromotionStatusCommand(id, active));
        return NoContent();
    }
}
