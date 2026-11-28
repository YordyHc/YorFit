using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Employees;
using YorFit.Application.UseCases.Employees.Commands.CreateEmployee;
using YorFit.Application.UseCases.Employees.Commands.DeleteEmployee;
using YorFit.Application.UseCases.Employees.Commands.UpdateEmployee;
using YorFit.Application.UseCases.Employees.Queries.FilterEmployees;
using YorFit.Application.UseCases.Employees.Queries.GetEmployeeById;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/empleados")]
public class EmployeesController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<EmployeeDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetEmployeeById(id));
    }

    [HttpGet("filtrado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<List<FilteredEmployeeDTO>>> GetFiltered(
        string? cargo,
        Guid? idPersona,
        bool? estado)
    {
        return await mediator.Send(new FilterEmployeesQuery(cargo, idPersona, estado));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateEmployeeDTO model)
    {
        var id = await mediator.Send(new CreateEmployeeCommand(
            model.IdPersona,
            model.Cargo,
            model.Sueldo,
            model.Moneda,
            model.FechaIngreso));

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
