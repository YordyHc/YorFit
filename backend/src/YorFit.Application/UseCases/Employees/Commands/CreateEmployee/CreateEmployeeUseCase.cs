using YorFit.Application.Contracts;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Employees.Commands.CreateEmployee;

public class CreateEmployeeUseCase(
    IEmployeeRepository repository,
    IUserRepository userRepository,
    IBranchRepository branchRepository,
    IRoleRepository roleRepository)
    : IRequestHandler<CreateEmployeeCommand, Guid>
{
    public async Task<Guid> Handle(CreateEmployeeCommand command)
    {
        var nombreUsuario = command.Usuario.NombreUsuario?.Trim();
        var email = Email.Crear(command.Usuario.Email);

        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new BusinessRuleException("El nombre de usuario es obligatorio.");

        if (await userRepository.ExisteNombreUsuario(nombreUsuario))
            throw new BusinessRuleException($"Ya existe un usuario con el nombre: {nombreUsuario}");

        if (await userRepository.ExisteEmail(email.Valor))
            throw new BusinessRuleException($"Ya existe un usuario con el correo: {email.Valor}");

        if (await branchRepository.ObtenerPorId(command.Usuario.IdSede) is null)
            throw new BusinessRuleException("La sede seleccionada no existe.");

        var role = await roleRepository.ObtenerPorId(command.Usuario.IdRol);
        if (role is null || !role.Estado)
            throw new BusinessRuleException("El rol seleccionado no está disponible.");

        var person = Person.Crear(
            command.Persona.Nombres,
            command.Persona.Apellidos,
            IdentityDocument.Crear(
                command.Persona.TipoDocumento,
                command.Persona.NumeroDocumento),
            Phone.Crear(command.Persona.NumeroNacional, command.Persona.CodigoPais),
            Address.Crear(
                command.Persona.LineaDireccion1,
                command.Persona.LineaDireccion2,
                command.Persona.Distrito,
                command.Persona.Provincia,
                command.Persona.Referencia,
                command.Persona.Pais),
            command.Persona.FechaNacimiento);

        var user = User.Crear(
            person.Id,
            command.Usuario.IdSede,
            role.Id,
            nombreUsuario,
            email,
            command.Usuario.PasswordHash,
            command.Usuario.RequiereCambioPassword);

        var employee = Employee.Crear(
            person.Id,
            command.Cargo,
            Money.Crear(command.Sueldo, command.Moneda),
            command.FechaIngreso);

        await repository.AgregarRegistroCompleto(person, user, employee);
        return employee.Id;
    }
}
