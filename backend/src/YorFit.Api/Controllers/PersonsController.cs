using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Persons;
using YorFit.Application.UseCases.Persons.Commands.CreatePerson;
using YorFit.Application.UseCases.Persons.Commands.DeletePerson;
using YorFit.Application.UseCases.Persons.Commands.UpdatePerson;
using YorFit.Application.UseCases.Persons.Queries.FilterPersons;
using YorFit.Application.UseCases.Persons.Queries.GetPersonById;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/personas")]
public class PersonsController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<PersonDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetPersonById(id));
    }

    [HttpGet("filtrado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista + "," + RoleNames.Entrenador)]
    public async Task<ActionResult<List<FilteredPersonDTO>>> GetFiltered(
        string? nombres,
        string? apellidos,
        string? numeroDocumento,
        bool? activo)
    {
        return await mediator.Send(
            new FilterPersonsQuery(nombres, apellidos, numeroDocumento, activo));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreatePersonDTO model)
    {
        var id = await mediator.Send(new CreatePersonCommand(
            model.Nombres,
            model.Apellidos,
            model.TipoDocumento,
            model.NumeroDocumento,
            model.CodigoPais,
            model.NumeroNacional,
            model.LineaDireccion1,
            model.LineaDireccion2,
            model.Distrito,
            model.Provincia,
            model.Referencia,
            model.Pais,
            model.FechaNacimiento));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdatePersonDTO model)
    {
        await mediator.Send(new UpdatePersonCommand(
            id,
            model.Nombres,
            model.Apellidos,
            model.TipoDocumento,
            model.NumeroDocumento,
            model.CodigoPais,
            model.NumeroNacional,
            model.LineaDireccion1,
            model.LineaDireccion2,
            model.Distrito,
            model.Provincia,
            model.Referencia,
            model.Pais,
            model.FechaNacimiento));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeletePersonCommand(id));
        return NoContent();
    }
}
