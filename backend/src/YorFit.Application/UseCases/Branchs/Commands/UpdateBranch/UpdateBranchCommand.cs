using System;
using System.Collections.Generic;
using System.Text;
using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.Branchs.Commands.UpdateBranch;

public record UpdateBranchCommand(
    Guid Id,
    string Nombre,
    string Codigo,
    string ZonaHoraria,
    string LineaDireccion1,
    string? LineaDireccion2,
    string Distrito,
    string Provincia,
    string? Referencia,
    string Pais,
    string CodigoPais,
    string NumeroNacional
) : IRequest;