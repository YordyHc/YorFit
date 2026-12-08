using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Trainers.Queries.FilterTrainers;

public class FilterTrainersUseCase(ITrainerRepository repository)
    : IRequestHandler<FilterTrainersQuery, PagedResult<FilteredTrainerDTO>>
{
    public async Task<PagedResult<FilteredTrainerDTO>> Handle(FilterTrainersQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        var trainers = await repository.ObtenerFiltradoPaginado(
            query.Especialidad,
            query.IdEmpleado,
            query.Estado,
            offset,
            query.TamanoPagina);

        return trainers.Map(trainer => new FilteredTrainerDTO(
            trainer.Id,
            trainer.IdEmpleado,
            trainer.Especialidad,
            trainer.Estado));
    }
}
