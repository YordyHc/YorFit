using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Members;
using YorFit.Application.UseCases.Members.Commands.CreateMember;
using YorFit.Application.UseCases.Members.Commands.DeleteMember;
using YorFit.Application.UseCases.Members.Commands.UpdateMember;
using YorFit.Application.UseCases.Members.Queries.FilterMembers;
using YorFit.Application.UseCases.Members.Queries.GetMemberById;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/socios")]
public class MembersController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<MemberDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetMemberById(id));
    }

    [HttpGet("filtrado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<List<FilteredMemberDTO>>> GetFiltered(
        string? codigoSocio,
        Guid? idPersona,
        bool? estado)
    {
        return await mediator.Send(new FilterMembersQuery(codigoSocio, idPersona, estado));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateMemberDTO model)
    {
        var id = await mediator.Send(new CreateMemberCommand(
            model.IdPersona,
            model.CodigoSocio,
            model.FechaIngreso,
            model.IdPlan,
            model.FechaInicio,
            model.IdPromociones));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateMemberDTO model)
    {
        await mediator.Send(new UpdateMemberCommand(id, model.CodigoSocio, model.FechaIngreso));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteMemberCommand(id));
        return NoContent();
    }
}
