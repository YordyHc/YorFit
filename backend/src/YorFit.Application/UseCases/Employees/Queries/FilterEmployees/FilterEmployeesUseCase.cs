using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Employees.Queries.FilterEmployees;

public class FilterEmployeesUseCase(IEmployeeRepository repository)
    : IRequestHandler<FilterEmployeesQuery, PagedResult<FilteredEmployeeDTO>>
{
    public async Task<PagedResult<FilteredEmployeeDTO>> Handle(FilterEmployeesQuery query)
    {
        var offset = PaginationRules.GetOffset(query.Pagina, query.TamanoPagina);
        var employees = await repository.ObtenerFiltradoPaginado(
            query.Cargo,
            query.IdPersona,
            query.Estado,
            offset,
            query.TamanoPagina);

        return employees.Map(employee => new FilteredEmployeeDTO(
            employee.Id,
            employee.IdPersona,
            employee.Cargo,
            employee.Sueldo.Amount,
            employee.Sueldo.Currency,
            employee.Estado));
    }
}
