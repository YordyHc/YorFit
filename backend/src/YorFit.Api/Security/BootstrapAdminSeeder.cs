using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;
using System.Globalization;

namespace YorFit.Api.Security;

public static class BootstrapAdminSeeder
{
    public static async Task SeedBootstrapAdminAsync(this WebApplication app)
    {
        await SeedBootstrapAdminAsync(app.Services);
    }

    public static async Task SeedBootstrapAdminAsync(IServiceProvider serviceProvider)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var roles = services.GetRequiredService<IRoleRepository>();
        var users = services.GetRequiredService<IUserRepository>();
        var persons = services.GetRequiredService<IPersonRepository>();
        var branches = services.GetRequiredService<IBranchRepository>();
        var administrator = await roles.ObtenerPorNombre(RoleNames.Administrador)
            ?? throw new InvalidOperationException("El rol Administrador no existe después de sembrar roles.");

        if (await users.ExistePorRol(administrator.Id))
            return;

        var configuration = services.GetRequiredService<IConfiguration>();
        var email = Email.Crear(Required(configuration, "BootstrapAdmin:Email"));
        var password = Required(configuration, "BootstrapAdmin:Password");
        var username = Required(configuration, "BootstrapAdmin:NombreUsuario");

        if (password.Length < 12 || password.Length > 128)
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Password debe contener entre 12 y 128 caracteres.");
        }

        if (await users.ObtenerPorEmail(email.Valor) is not null)
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Email ya pertenece a un usuario que no tiene el rol Administrador.");
        }

        var documentTypeValue = Required(configuration, "BootstrapAdmin:Persona:TipoDocumento");
        if (!Enum.TryParse<IdentityDocumentType>(documentTypeValue, true, out var documentType) ||
            !Enum.IsDefined(documentType))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Persona:TipoDocumento no es un tipo de documento válido.");
        }

        var birthDateValue = Required(configuration, "BootstrapAdmin:Persona:FechaNacimiento");
        if (!DateOnly.TryParseExact(
                birthDateValue,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthDate))
        {
            throw new InvalidOperationException(
                "BootstrapAdmin:Persona:FechaNacimiento debe usar el formato yyyy-MM-dd.");
        }

        var branch = Branch.Crear(
            Required(configuration, "BootstrapAdmin:Sede:Nombre"),
            Required(configuration, "BootstrapAdmin:Sede:Codigo"),
            Required(configuration, "BootstrapAdmin:Sede:ZonaHoraria"),
            ReadAddress(configuration, "BootstrapAdmin:Sede:Direccion"),
            ReadPhone(configuration, "BootstrapAdmin:Sede:Telefono"));
        var branchMatch = (await branches.ObtenerFiltrado(null, branch.Codigo, null))
            .FirstOrDefault(candidate => candidate.Codigo == branch.Codigo);
        if (branchMatch is not null && !branchMatch.Activo)
            throw new InvalidOperationException("La Sede configurada para BootstrapAdmin está inactiva.");

        var person = Person.Crear(
            Required(configuration, "BootstrapAdmin:Persona:Nombres"),
            Required(configuration, "BootstrapAdmin:Persona:Apellidos"),
            IdentityDocument.Crear(
                documentType,
                Required(configuration, "BootstrapAdmin:Persona:NumeroDocumento")),
            ReadPhone(configuration, "BootstrapAdmin:Persona:Telefono"),
            ReadAddress(configuration, "BootstrapAdmin:Persona:Direccion"),
            birthDate);
        var personMatch = (await persons.ObtenerFiltrado(
                null,
                null,
                person.DocumentoIdentidad.Numero,
                null))
            .FirstOrDefault(candidate =>
                candidate.DocumentoIdentidad.Tipo == person.DocumentoIdentidad.Tipo &&
                candidate.DocumentoIdentidad.Numero == person.DocumentoIdentidad.Numero);
        if (personMatch is not null && !personMatch.Activo)
            throw new InvalidOperationException("La Persona configurada para BootstrapAdmin está inactiva.");

        if (branchMatch is null)
            await branches.Agregar(branch);

        if (personMatch is null)
            await persons.Agregar(person);

        var hasher = services.GetRequiredService<IPasswordHasher<string>>();
        var user = User.Crear(
            personMatch?.Id ?? person.Id,
            branchMatch?.Id ?? branch.Id,
            administrator.Id,
            username,
            email,
            hasher.HashPassword(email.Valor, password),
            false);

        await users.Agregar(user);
    }

    private static string Required(IConfiguration configuration, string key)
    {
        var value = configuration[key];
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidOperationException($"Configure {key} para crear la cuenta Administrador inicial.");

        return value;
    }

    private static Phone ReadPhone(IConfiguration configuration, string prefix) =>
        Phone.Crear(
            Required(configuration, $"{prefix}:NumeroNacional"),
            Required(configuration, $"{prefix}:CodigoPais"));

    private static Address ReadAddress(IConfiguration configuration, string prefix) =>
        Address.Crear(
            Required(configuration, $"{prefix}:Linea1"),
            configuration[$"{prefix}:Linea2"],
            Required(configuration, $"{prefix}:Distrito"),
            Required(configuration, $"{prefix}:Provincia"),
            configuration[$"{prefix}:Referencia"],
            Required(configuration, $"{prefix}:Pais"));
}
