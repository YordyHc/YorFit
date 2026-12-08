using System;
using System.Collections.Generic;
using System.Text;
using YorFit.Application.Utilities.Mediator;
using YorFit.Application.Utilities;

namespace YorFit.Application.UseCases.Branchs.Queries.FilterBranchs;

public record FilterBranchsQuery(
    string? Nombre,
    string? Codigo,
    bool? Activo,
    int Pagina = 1,
    int TamanoPagina = PaginationRules.DefaultPageSize)
    : IRequest<PagedResult<FilteredBranchDTO>>;