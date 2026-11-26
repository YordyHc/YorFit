using YorFit.Domain.Entities;

namespace YorFit.Application.Contracts;

public interface IEnvioCredencialRepository
{
    Task Agregar(EnvioCredencial envio);
    Task<EnvioCredencial?> ObtenerPorId(Guid id);
    Task<List<EnvioCredencial>> ObtenerFiltrado(
        Guid? idUsuario,
        string? estado,
        int omitir,
        int tomar);
    Task Actualizar(EnvioCredencial envio);
}
