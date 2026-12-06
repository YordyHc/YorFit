using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;
using YorFit.Infrastructure.Persistence;

namespace YorFit.Tests;

public class ListMembersRepositoryTests
{
    [Fact]
    public async Task ObtenerListado_IncluyePersonaYSoloSociosConMembresiaVigente()
    {
        await using var postgres = new PostgreSqlBuilder("postgres:16-alpine")
            .WithDatabase("yorfit_test")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .Build();

        await postgres.StartAsync();

        await using var factory = new PostgresApiFactory(postgres.GetConnectionString());
        await factory.ApplyMigrationsAsync();

        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var repository = scope.ServiceProvider.GetRequiredService<IMemberRepository>();

        var branch = Branch.Crear(
            "Sede de Lima",
            "LIMA-LIST",
            "America/Lima",
            Address.Crear("Calle 1", null, "Distrito", "Lima", null, "Perú"),
            Phone.Crear("999111222", "+51"));
        var plan = MembershipPlan.Crear(
            branch.Id,
            "Plan diario",
            1,
            MembershipPlan.UnidadDias,
            Money.Crear(10m, "PEN"));
        var person = CrearPersona("LIST-1", "Andrea", "Socio");
        var personSinMembresia = CrearPersona("LIST-2", "Bruno", "SinMembresía");
        var hoy = Branch.ObtenerFechaLocal(DateTimeOffset.UtcNow, branch.ZonaHoraria);
        var member = Member.Crear(person.Id, "LIMA-LIST-1", DateTimeOffset.UtcNow);
        var memberSinMembresia = Member.Crear(
            personSinMembresia.Id,
            "LIMA-LIST-2",
            DateTimeOffset.UtcNow);
        var membership = Membership.Crear(member.Id, plan, null, hoy, hoy);

        context.AddRange(branch, plan, person, personSinMembresia, member, memberSinMembresia, membership);
        await context.SaveChangesAsync();

        var result = await repository.ObtenerListado(null, null);

        var listedMember = Assert.Single(result);
        Assert.Equal(member.Id, listedMember.Id);
        Assert.Equal(person.Nombres, listedMember.Persona.Nombres);
        Assert.Equal(person.Apellidos, listedMember.Persona.Apellidos);
        Assert.Equal(person.FechaNacimiento, listedMember.Persona.FechaNacimiento);
        Assert.Equal(Membership.EstadoActiva, listedMember.Membresia.Estado);
        Assert.Equal(hoy, listedMember.Membresia.FechaInicio);
        Assert.Equal(hoy, listedMember.Membresia.FechaFin);
    }

    private static Person CrearPersona(string numeroDocumento, string nombres, string apellidos) =>
        Person.Crear(
            nombres,
            apellidos,
            IdentityDocument.Crear(IdentityDocumentType.Dni, numeroDocumento),
            Phone.Crear("999111222"),
            Address.Crear("Calle 2", null, "Distrito", "Lima", null, "Perú"),
            new DateOnly(1990, 1, 1));
}
