using System;
using System.Collections.Generic;
using System.Text;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Roles.Queries.FilterRoles;

public record FilterRolesQuery(
    string? Nombre,
    bool? Estado,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize)
    : IRequest<PagedResult<FilteredRoleDTO>>;