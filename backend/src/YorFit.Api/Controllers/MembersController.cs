using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Members;
using YorFit.Api.DTOs;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Members.Commands.CreateMember;
using YorFit.Application.UseCases.Members.Commands.DeleteMember;
using YorFit.Application.UseCases.Members.Queries.FilterMembers;
using YorFit.Application.UseCases.Members.Queries.GetMemberById;
using YorFit.Application.UseCases.Members.Queries.ListMembers;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/socios")]
public class MembersController(IMediator mediator, IPasswordHasher<string> passwordHasher) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<MemberDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetMemberById(id));
    }

    [HttpGet("filtrado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FilteredMemberDTO>>>> GetFiltered(
        string? codigoSocio,
        Guid? idPersona,
        bool? estado,
        int pagina = 1,
        int tamanoPagina = PaginationRules.DefaultPageSize)
    {
        var result = await mediator.Send(new FilterMembersQuery(
            codigoSocio,
            idPersona,
            estado,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }

    [HttpGet("listado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<ListMemberDTO>>>> GetFiltered(
        string? codigoSocio,
        bool? estado,
        int pagina = 1,
        int tamanoPagina = PaginationRules.DefaultPageSize)
    {
        var result = await mediator.Send(new ListMembersQuery(
            codigoSocio,
            estado,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateMemberDTO model)
    {
        var id = await mediator.Send(new CreateMemberCommand(
            model.Persona.Nombres,
            model.Persona.Apellidos,
            model.Persona.TipoDocumento,
            model.Persona.NumeroDocumento,
            model.Persona.CodigoPais,
            model.Persona.NumeroNacional,
            model.Persona.LineaDireccion1,
            model.Persona.LineaDireccion2,
            model.Persona.Distrito,
            model.Persona.Provincia,
            model.Persona.Referencia,
            model.Persona.Pais,
            model.Persona.FechaNacimiento,
            model.Usuario.IdSede,
            model.Usuario.NombreUsuario,
            model.Usuario.Email,
            passwordHasher.HashPassword(model.Usuario.Email, model.Usuario.Password),
            model.Usuario.RequiereCambioPassword,
            model.IdPlan,
            model.IdPromociones));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteMemberCommand(id));
        return NoContent();
    }
}
