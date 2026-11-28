using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using YorFit.Api.DTOs.Users;
using YorFit.Application.UseCases.Users.Commands.CreateUser;
using YorFit.Application.UseCases.Users.Commands.DeleteUser;
using YorFit.Application.UseCases.Users.Commands.UpdateUser;
using YorFit.Application.UseCases.Users.Queries.FilterUsers;
using YorFit.Application.UseCases.Users.Queries.GetUserById;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[ApiController]
[Authorize(Roles = RoleNames.Administrador)]
[Route("api/usuarios")]
public class UsersController(IMediator mediator, IPasswordHasher<string> passwordHasher) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetUserById(id));
    }

    [HttpGet("filtrado")]
    public async Task<ActionResult<List<FilteredUserDTO>>> GetFiltered(
        string? nombreUsuario,
        string? email,
        Guid? idSede,
        Guid? idRol,
        bool? estado)
    {
        return await mediator.Send(
            new FilterUsersQuery(nombreUsuario, email, idSede, idRol, estado));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateUserDTO model)
    {
        var id = await mediator.Send(new CreateUserCommand(
            model.IdPersona,
            model.IdSede,
            model.IdRol,
            model.NombreUsuario,
            model.Email,
            passwordHasher.HashPassword(model.Email, model.Password),
            model.RequiereCambioPassword));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserDTO model)
    {
        await mediator.Send(new UpdateUserCommand(
            id,
            model.IdSede,
            model.IdRol,
            model.NombreUsuario,
            model.Email));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteUserCommand(id));
        return NoContent();
    }
}
