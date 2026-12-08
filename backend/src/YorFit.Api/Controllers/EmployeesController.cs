using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Employees;
using YorFit.Api.DTOs;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Employees.Commands.CreateEmployee;
using YorFit.Application.UseCases.Employees.Commands.DeleteEmployee;
using YorFit.Application.UseCases.Employees.Commands.UpdateEmployee;
using YorFit.Application.UseCases.Employees.Queries.FilterEmployees;
using YorFit.Application.UseCases.Employees.Queries.GetEmployeeById;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/empleados")]
public class EmployeesController(
    IMediator mediator,
    IPasswordHasher<string> passwordHasher) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<EmployeeDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetEmployeeById(id));
    }

    [HttpGet("filtrado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FilteredEmployeeDTO>>>> GetFiltered(
        string? cargo,
        Guid? idPersona,
        bool? estado,
        int pagina = 1,
        int tamanoPagina = PaginationRules.DefaultPageSize)
    {
        var result = await mediator.Send(new FilterEmployeesQuery(
            cargo,
            idPersona,
            estado,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateEmployeeDTO model)
    {
        var id = await mediator.Send(new CreateEmployeeCommand(
            new CreateEmployeePersonCommand(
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
                model.Persona.FechaNacimiento),
            model.Cargo,
            model.Sueldo,
            model.Moneda,
            model.FechaIngreso,
            new CreateEmployeeUserCommand(
                model.Usuario.IdSede,
                model.Usuario.IdRol,
                model.Usuario.NombreUsuario,
                model.Usuario.Email,
                passwordHasher.HashPassword(model.Usuario.Email, model.Usuario.Password),
                model.Usuario.RequiereCambioPassword)));

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateEmployeeDTO model)
    {
        await mediator.Send(new UpdateEmployeeCommand(
            id,
            model.Cargo,
            model.Sueldo,
            model.Moneda,
            model.FechaIngreso));

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteEmployeeCommand(id));
        return NoContent();
    }
}
