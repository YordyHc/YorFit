using YorFit.Domain.Entities;

namespace YorFit.Application.Contracts;

public interface ICredentialDeliveryRepository
{
    Task Agregar(CredentialDelivery envio);
    Task<CredentialDelivery?> ObtenerPorId(Guid id);
    Task<List<CredentialDelivery>> ObtenerFiltrado(
        Guid? idUsuario,
        string? estado,
        int omitir,
        int tomar);
    Task<int> ContarFiltrado(Guid? idUsuario, string? estado);
    Task Actualizar(CredentialDelivery envio);
}
