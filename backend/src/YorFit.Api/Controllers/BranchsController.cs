using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YorFit.Api.DTOs;
using YorFit.Application.Utilities;
using YorFit.Application.UseCases.Branchs.Commands.UpdateBranch;
using YorFit.Application.UseCases.Branchs.Commands.ChangeBranchStatus;
using YorFit.Application.UseCases.Branchs.Commands.CreateBranch;
using YorFit.Application.UseCases.Branchs.Queries.GetBranchById;
using YorFit.Application.UseCases.Branchs.Queries.FilterBranchs;
using YorFit.Application.UseCases.Branchs.Commands.DeleteBranch;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;

namespace YorFit.Api.Controllers;

[Authorize(Roles = RoleNames.Administrador)]
[Route("api/sedes")]
public class BranchsController(IMediator mediador): ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<BranchDetailDTO>> Get(Guid id)
    {
        var consulta = new QueryGetBranchById(id);
        return await mediador.Send(consulta);
    }

    [HttpGet("filtrado")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<FilteredBranchDTO>>>> GetFiltrado(
        string? nombre,
        string? codigo,
        [FromQuery] bool? activo,
        int pagina = 1,
        int tamanoPagina = PaginationRules.DefaultPageSize)
    {
        var result = await mediador.Send(new FilterBranchsQuery(
            nombre,
            codigo,
            activo,
            pagina,
            tamanoPagina));
        return Ok(ApiResponseFactory.Paged(result, pagina, tamanoPagina));
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> Create([FromBody] CreateBranchDTO modelo)
    {
        var comando = new CreateBranchCommand(
            Nombre: modelo.Nombre,
            Codigo: modelo.Codigo,
            ZonaHoraria: modelo.ZonaHoraria,
            LineaDireccion1: modelo.LineaDireccion1,
            LineaDireccion2: modelo.LineaDireccion2,
            Distrito: modelo.Distrito,
            Provincia: modelo.Provincia,
            Referencia: modelo.Referencia,
            Pais: modelo.Pais,
            CodigoPais: modelo.CodigoPais,
            NumeroNacional: modelo.NumeroNacional
        );

        var id = await mediador.Send(comando);

        return CreatedAtAction(nameof(Get), new { id }, id);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, [FromBody] UpdateBranchDTO modelo)
    {
        var comando = new UpdateBranchCommand(
            Id: id,
            Nombre: modelo.Nombre,
            Codigo: modelo.Codigo,
            ZonaHoraria: modelo.ZonaHoraria,
            LineaDireccion1: modelo.LineaDireccion1,
            LineaDireccion2: modelo.LineaDireccion2,
            Distrito: modelo.Distrito,
            Provincia: modelo.Provincia,
            Referencia: modelo.Referencia,
            Pais: modelo.Pais,
            CodigoPais: modelo.CodigoPais,
            NumeroNacional: modelo.NumeroNacional
        );

        await mediador.Send(comando);

        return NoContent();
    }

    [HttpPatch("{id}/estado")]
    public async Task<ActionResult> CambiarEstado(Guid id, [FromBody] ChangeBranchStatusDTO? modelo)
    {
        if (modelo?.Activo is not bool activo)
        {
            return BadRequest("El campo Activo es requerido.");
        }

        await mediador.Send(new ChangeBranchStatusCommand(id, activo));

        return NoContent();
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediador.Send(new DeleteBranchCommand(id));
        return NoContent();
    }
}
