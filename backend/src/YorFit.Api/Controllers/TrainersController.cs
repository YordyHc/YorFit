using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using YorFit.Domain.Entities;
using YorFit.Api.DTOs.Trainers;
using YorFit.Api.DTOs;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Trainers.Commands.CreateTrainer;
using YorFit.Application.UseCases.Trainers.Commands.DeleteTrainer;
using YorFit.Application.UseCases.Trainers.Commands.UpdateTrainer;
using YorFit.Application.UseCases.Trainers.Queries.FilterTrainers;
using YorFit.Application.UseCases.Trainers.Queries.GetTrainerById;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Api.Controllers;

[ApiController]
[Route("api/entrenadores")]
public class TrainersController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<TrainerDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetTrainerById(id));
    }

    [HttpGet("filtrado")]
    [Authorize(Roles = RoleNames.Administrador + "," + RoleNames.Recepcionista)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FilteredTrainerDTO>>>> GetFiltered(
        string? especialidad,
        Guid? idEmpleado,
        bool? estado,
        int pagina = 1,
        int tamanoPagina = PaginationRules.DefaultPageSize)
    {
        var result = await mediator.Send(new FilterTrainersQuery(
            especialidad,
            idEmpleado,
            estado,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateTrainerDTO model)
    {
        var id = await mediator.Send(new CreateTrainerCommand(model.IdEmpleado, model.Especialidad));
        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTrainerDTO model)
    {
        await mediator.Send(new UpdateTrainerCommand(id, model.Especialidad));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = RoleNames.Administrador)]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteTrainerCommand(id));
        return NoContent();
    }
}
