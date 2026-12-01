using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Members.Commands.CreateMember;

public record CreateMemberCommand(
    string Nombres,
    string Apellidos,
    IdentityDocumentType TipoDocumento,
    string NumeroDocumento,
    string CodigoPais,
    string NumeroNacional,
    string LineaDireccion1,
    string? LineaDireccion2,
    string Distrito,
    string Provincia,
    string? Referencia,
    string Pais,
    DateOnly FechaNacimiento,
    Guid IdSede,
    string NombreUsuario,
    string Email,
    string PasswordHash,
    bool RequiereCambioPassword,
    string CodigoSocio,
    DateOnly FechaIngreso,
    Guid IdPlan,
    IReadOnlyCollection<Guid>? IdPromociones
) : IRequest<Guid>;
