using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Api.DTOs.MembershipPlans;
using YorFit.Application.UseCases.MembershipPlans;
using YorFit.Application.UseCases.MembershipPlans.Commands.ChangeMembershipPlanStatus;
using YorFit.Application.UseCases.MembershipPlans.Commands.CreateMembershipPlan;
using YorFit.Application.UseCases.MembershipPlans.Commands.UpdateMembershipPlan;
using YorFit.Application.UseCases.MembershipPlans.Queries.FilterMembershipPlans;
using YorFit.Application.UseCases.MembershipPlans.Queries.GetMembershipPlanById;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrador)]
[Route("api/planes-membresia")]
public sealed class MembershipPlansController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MembershipPlanDto>> Get(Guid id) =>
        await mediator.Send(new GetMembershipPlanByIdQuery(id));

    [HttpGet("filtrado")]
    public async Task<ActionResult<List<MembershipPlanDto>>> GetFiltered(
        Guid? idSede,
        string? nombre,
        string? estado) =>
        await mediator.Send(new FilterMembershipPlansQuery(idSede, nombre, estado));

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateMembershipPlanDTO model)
    {
        var id = await mediator.Send(new CreateMembershipPlanCommand(
            model.IdSede,
            model.Nombre,
            model.DuracionValor,
            model.UnidadDuracion,
            model.Precio,
            model.Moneda));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMembershipPlanDTO model)
    {
        await mediator.Send(new UpdateMembershipPlanCommand(
            id,
            model.Nombre,
            model.DuracionValor,
            model.UnidadDuracion,
            model.Precio,
            model.Moneda));

        return NoContent();
    }

    [HttpPatch("{id:guid}/estado")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeMembershipPlanStatusDTO? model)
    {
        if (model?.Activo is not bool active)
            return BadRequest("El campo Activo es requerido.");

        await mediator.Send(new ChangeMembershipPlanStatusCommand(id, active));
        return NoContent();
    }
}
