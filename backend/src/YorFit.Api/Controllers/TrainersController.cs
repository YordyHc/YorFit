using Microsoft.AspNetCore.Mvc;
using YorFit.Api.DTOs.Trainers;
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
    public async Task<ActionResult<TrainerDetailDTO>> Get(Guid id)
    {
        return await mediator.Send(new QueryGetTrainerById(id));
    }

    [HttpGet("filtrado")]
    public async Task<ActionResult<List<FilteredTrainerDTO>>> GetFiltered(
        string? especialidad,
        Guid? idEmpleado,
        bool? estado)
    {
        return await mediator.Send(new FilterTrainersQuery(especialidad, idEmpleado, estado));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateTrainerDTO model)
    {
        var id = await mediator.Send(new CreateTrainerCommand(model.IdEmpleado, model.Especialidad));
        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTrainerDTO model)
    {
        await mediator.Send(new UpdateTrainerCommand(id, model.Especialidad));
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteTrainerCommand(id));
        return NoContent();
    }
}
