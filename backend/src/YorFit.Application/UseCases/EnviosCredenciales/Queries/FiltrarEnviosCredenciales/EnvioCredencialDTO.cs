namespace YorFit.Application.UseCases.EnviosCredenciales.Queries.FiltrarEnviosCredenciales;

public record EnvioCredencialDTO(
    Guid Id,
    Guid IdUsuario,
    string Canal,
    string Estado,
    int Intentos,
    DateTimeOffset FechaIntento,
    DateTimeOffset? FechaEnvio,
    string? CodigoError);
