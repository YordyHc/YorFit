using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Trainers.Queries.FilterTrainers;

public record FilterTrainersQuery(
    string? Especialidad,
    Guid? IdEmpleado,
    bool? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize
) : IRequest<PagedResult<FilteredTrainerDTO>>;
