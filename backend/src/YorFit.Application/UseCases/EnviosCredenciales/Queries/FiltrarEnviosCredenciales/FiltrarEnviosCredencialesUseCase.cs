using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Exceptions;

namespace YorFit.Application.UseCases.EnviosCredenciales.Queries.FiltrarEnviosCredenciales;

public class FiltrarEnviosCredencialesUseCase(IEnvioCredencialRepository repository)
    : IRequestHandler<FiltrarEnviosCredencialesQuery, List<EnvioCredencialDTO>>
{
    public async Task<List<EnvioCredencialDTO>> Handle(FiltrarEnviosCredencialesQuery query)
    {
        if (query.Pagina < 1)
            throw new BusinessRuleException("La página debe ser mayor que cero.");

        if (query.TamanoPagina < 1 || query.TamanoPagina > 100)
            throw new BusinessRuleException("El tamaño de página debe estar entre 1 y 100.");

        if (query.Pagina > int.MaxValue / query.TamanoPagina)
            throw new BusinessRuleException("La página solicitada está fuera del rango permitido.");

        var envios = await repository.ObtenerFiltrado(
            query.IdUsuario,
            query.Estado,
            (query.Pagina - 1) * query.TamanoPagina,
            query.TamanoPagina);

        return envios.Select(envio => new EnvioCredencialDTO(
            envio.Id,
            envio.IdUsuario,
            envio.Canal,
            envio.Estado,
            envio.Intentos,
            envio.FechaIntento,
            envio.FechaEnvio,
            envio.CodigoError)).ToList();
    }
}
