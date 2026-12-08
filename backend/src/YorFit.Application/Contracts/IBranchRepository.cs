using System;
using System.Collections.Generic;
using System.Text;
using YorFit.Domain.Entities;
using YorFit.Application.Utilities;

namespace YorFit.Application.Contracts;

public interface IBranchRepository
{
    Task Agregar(Branch sede);
    Task<bool> Existe(string nombre);
    Task<bool> ExisteCodigo(string codigo);
    Task<Branch?> ObtenerPorId(Guid id);
    Task Actualizar(Branch sede);
    Task<List<Branch>> ObtenerFiltrado(string? nombre, string? codigo, bool? activo);
    Task<PagedResult<Branch>> ObtenerFiltradoPaginado(
        string? nombre,
        string? codigo,
        bool? activo,
        int offset,
        int pageSize);
    Task Eliminar(Branch sede);
}