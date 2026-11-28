using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Memberships;
using YorFit.Application.UseCases.Memberships;
using YorFit.Application.UseCases.Memberships.Commands.ActivateMembership;
using YorFit.Application.UseCases.Memberships.Commands.CancelMembership;
using YorFit.Application.UseCases.Memberships.Commands.CreateMembership;
using YorFit.Application.UseCases.Memberships.Commands.ExpireMembership;
using YorFit.Application.UseCases.Memberships.Queries.GetMemberMembershipHistory;
using YorFit.Application.UseCases.Memberships.Queries.GetMembershipById;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/membresias")]
public sealed class MembershipsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<MembershipDto>> Get(Guid id) =>
        await mediator.Send(new GetMembershipByIdQuery(id));

    [HttpGet("socio/{idSocio:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<List<MembershipDto>>> GetMemberHistory(
        Guid idSocio,
        string? estado) =>
        await mediator.Send(new GetMemberMembershipHistoryQuery(idSocio, estado));

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateMembershipDTO model)
    {
        var id = await mediator.Send(new CreateMembershipCommand(
            model.IdSocio,
            model.IdPlan,
            model.IdMembresiaAnterior,
            model.FechaInicio,
            model.IdPromociones));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPatch("{id:guid}/activar")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Activate(Guid id)
    {
        await mediator.Send(new ActivateMembershipCommand(id));
        return NoContent();
    }

    [HttpPatch("{id:guid}/cancelar")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Cancel(Guid id)
    {
        await mediator.Send(new CancelMembershipCommand(id));
        return NoContent();
    }

    [HttpPatch("{id:guid}/vencer")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Expire(Guid id)
    {
        await mediator.Send(new ExpireMembershipCommand(id));
        return NoContent();
    }
}
