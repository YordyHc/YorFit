using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Employees.Commands.CreateEmployee;

public record CreateEmployeeCommand(
    CreateEmployeePersonCommand Persona,
    string Cargo,
    decimal Sueldo,
    string Moneda,
    DateOnly FechaIngreso,
    CreateEmployeeUserCommand Usuario
) : IRequest<Guid>;

public record CreateEmployeePersonCommand(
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
    DateOnly FechaNacimiento);

public record CreateEmployeeUserCommand(
    Guid IdSede,
    Guid IdRol,
    string NombreUsuario,
    string Email,
    string PasswordHash,
    bool RequiereCambioPassword);
