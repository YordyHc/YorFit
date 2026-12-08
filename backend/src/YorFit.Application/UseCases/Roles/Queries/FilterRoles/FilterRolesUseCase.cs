using System;
using System.Collections.Generic;
using System.Text;
using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;
using YorFit.Domain.Entities;

namespace YorFit.Application.UseCases.Roles.Queries.FilterRoles;

public class FilterRolesUseCase(IRoleRepository repositorio)
    : IRequestHandler<FilterRolesQuery, PagedResult<FilteredRoleDTO>>
{
    public async Task<PagedResult<FilteredRoleDTO>> Handle(FilterRolesQuery request)
    {
        var offset = PaginationRules.GetOffset(request.Pagina, request.TamanoPagina);
        var roles = await repositorio.ObtenerFiltradoPaginado(
            request.Nombre,
            request.Estado,
            offset,
            request.TamanoPagina);
        return roles.Map(role => role.ADto());
    }
}