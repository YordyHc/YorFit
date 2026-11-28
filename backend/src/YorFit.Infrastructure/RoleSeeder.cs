using YorFit.Application.Contracts;
using YorFit.Domain.Entities;

namespace YorFit.Infrastructure;

public static class RoleSeeder
{
    private static readonly (string Nombre, string Descripcion)[] RolesIniciales =
    [
        (RoleNames.Administrador, "Acceso administrativo completo."),
        (RoleNames.Recepcionista, "Atención de socios y gestión de membresías."),
        (RoleNames.Entrenador, "Consulta de personas, socios y membresías."),
        (RoleNames.Socio, "Acceso de autoservicio para socios.")
    ];

    public static async Task SeedRolesAsync(IRoleRepository repository)
    {
        foreach (var (nombre, descripcion) in RolesIniciales)
        {
            if (!await repository.Existe(nombre))
                await repository.Agregar(Role.Crear(nombre, descripcion));
        }
    }
}
