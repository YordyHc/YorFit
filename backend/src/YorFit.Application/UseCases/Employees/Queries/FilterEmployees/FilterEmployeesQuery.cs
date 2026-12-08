using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Employees.Queries.FilterEmployees;

public record FilterEmployeesQuery(
    string? Cargo,
    Guid? IdPersona,
    bool? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize
) : IRequest<PagedResult<FilteredEmployeeDTO>>;
