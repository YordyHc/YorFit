using YorFit.Application.Contracts;
using YorFit.Application.UseCases.Memberships;
using YorFit.Application.Utilities.Mediator;
using YorFit.Domain.Entities;
using YorFit.Domain.Exceptions;
using YorFit.Domain.ValuableObjects;

namespace YorFit.Application.UseCases.Members.Commands.CreateMember;

public class CreateMemberUseCase(
    IMemberRepository repository,
    IUserRepository userRepository,
    IBranchRepository branchRepository,
    IRoleRepository roleRepository,
    MembershipBuilder membershipBuilder)
    : IRequestHandler<CreateMemberCommand, Guid>
{
    public async Task<Guid> Handle(CreateMemberCommand command)
    {
        var codigoSocio = command.CodigoSocio?.Trim();
        if (string.IsNullOrWhiteSpace(codigoSocio))
            throw new BusinessRuleException("El código de socio es obligatorio.");

        if (await repository.ExisteCodigoSocio(codigoSocio))
            throw new BusinessRuleException($"Ya existe un socio con el código: {codigoSocio}");

        var nombreUsuario = command.NombreUsuario?.Trim();
        var email = Email.Crear(command.Email);

        if (string.IsNullOrWhiteSpace(nombreUsuario))
            throw new BusinessRuleException("El nombre de usuario es obligatorio.");

        if (await userRepository.ExisteNombreUsuario(nombreUsuario))
            throw new BusinessRuleException($"Ya existe un usuario con el nombre: {nombreUsuario}");

        if (await userRepository.ExisteEmail(email.Valor))
            throw new BusinessRuleException($"Ya existe un usuario con el correo: {email.Valor}");

        if (await branchRepository.ObtenerPorId(command.IdSede) is null)
            throw new BusinessRuleException("La sede seleccionada no existe.");

        var role = await roleRepository.ObtenerPorNombre(RoleNames.Socio);
        if (role is null || !role.Estado)
            throw new BusinessRuleException("El rol Socio no está disponible.");

        var person = Person.Crear(
            command.Nombres,
            command.Apellidos,
            IdentityDocument.Crear(command.TipoDocumento, command.NumeroDocumento),
            Phone.Crear(command.NumeroNacional, command.CodigoPais),
            Address.Crear(
                command.LineaDireccion1,
                command.LineaDireccion2,
                command.Distrito,
                command.Provincia,
                command.Referencia,
                command.Pais),
            command.FechaNacimiento);

        var user = User.Crear(
            person.Id,
            command.IdSede,
            role.Id,
            nombreUsuario,
            email,
            command.PasswordHash,
            command.RequiereCambioPassword);

        var member = Member.Crear(person.Id, codigoSocio, command.FechaIngreso);
        var (membership, promotions) = await membershipBuilder.Crear(
            member,
            command.IdPlan,
            null,
            null,
            command.IdPromociones);

        await repository.AgregarRegistroCompleto(person, user, member, membership, promotions);
        return member.Id;
    }
}
