using YorFit.Application.Utilities.Mediator;

namespace YorFit.Application.UseCases.EnviosCredenciales.Queries.FiltrarEnviosCredenciales;

public record FiltrarEnviosCredencialesQuery(
    Guid? IdUsuario,
    string? Estado,
    int Pagina = 1,
    int TamanoPagina = 50) : IRequest<List<EnvioCredencialDTO>>;
