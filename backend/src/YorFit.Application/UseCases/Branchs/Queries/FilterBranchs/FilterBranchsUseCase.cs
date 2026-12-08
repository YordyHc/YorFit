using System;
using System.Collections.Generic;
using System.Text;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;
using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.Branchs.Queries.FilterBranchs;

public class FilterBranchsUseCase(IBranchRepository repositorio)
    : IRequestHandler<FilterBranchsQuery, PagedResult<FilteredBranchDTO>>
{
    public async Task<PagedResult<FilteredBranchDTO>> Handle(FilterBranchsQuery request)
    {
        var offset = PaginationRules.GetOffset(request.Pagina, request.TamanoPagina);
        var sedes = await repositorio.ObtenerFiltradoPaginado(
            request.Nombre,
            request.Codigo,
            request.Activo,
            offset,
            request.TamanoPagina);
        return sedes.Map(sede => sede.ADto());
    }
}