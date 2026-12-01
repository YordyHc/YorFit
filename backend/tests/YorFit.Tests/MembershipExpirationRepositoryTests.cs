using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using YorFit.Application.Contracts;
using YorFit.Domain.Entities;
using YorFit.Domain.ValuableObjects;
using YorFit.Infrastructure.Persistence;

namespace YorFit.Tests;

public class MembershipExpirationRepositoryTests
{
    [Fact]
    public async Task VencerMembresiasVencidas_RespetaLaFechaLocalYEsIdempotente()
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
        var repository = scope.ServiceProvider.GetRequiredService<IMembershipRepository>();

        var branch = Branch.Crear(
            "Sede de Los Ángeles",
            "LOSANGELES",
            "America/Los_Angeles",
            Address.Crear("Street 1", null, "District", "California", null, "United States"),
            Phone.Crear("5551234567", "+1"));
        var plan = MembershipPlan.Crear(
            branch.Id,
            "Plan diario",
            1,
            MembershipPlan.UnidadDias,
            Money.Crear(10m, "USD"));
        var person = Person.Crear(
            "Alex",
            "Example",
            IdentityDocument.Crear(IdentityDocumentType.Pasaporte, "TEST-EXPIRY-1"),
            Phone.Crear("5551234567", "+1"),
            Address.Crear("Street 2", null, "District", "California", null, "United States"),
            new DateOnly(1990, 1, 1));
        var member = Member.Crear(
            person.Id,
            "LOSANGELES-1",
            new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero));

        var expiredMembership = CrearMembresia(
            member.Id,
            plan,
            new DateOnly(2026, 3, 7));
        var activeMembership = CrearMembresia(
            member.Id,
            plan,
            new DateOnly(2026, 3, 8));
        var cancelledMembership = CrearMembresia(
            member.Id,
            plan,
            new DateOnly(2026, 3, 6),
            cancelar: true);

        context.AddRange(branch, plan, person, member, expiredMembership, activeMembership, cancelledMembership);
        await context.SaveChangesAsync();

        var beforeLocalMidnight = await repository.VencerMembresiasVencidas(
            new DateTimeOffset(2026, 3, 8, 7, 30, 0, TimeSpan.Zero),
            CancellationToken.None);
        var afterLocalMidnight = await repository.VencerMembresiasVencidas(
            new DateTimeOffset(2026, 3, 8, 8, 30, 0, TimeSpan.Zero),
            CancellationToken.None);
        var repeated = await repository.VencerMembresiasVencidas(
            new DateTimeOffset(2026, 3, 8, 8, 30, 0, TimeSpan.Zero),
            CancellationToken.None);
        var statuses = await context.Memberships
            .AsNoTracking()
            .ToDictionaryAsync(membership => membership.Id, membership => membership.Estado);

        Assert.Equal(0, beforeLocalMidnight);
        Assert.Equal(1, afterLocalMidnight);
        Assert.Equal(0, repeated);
        Assert.Equal(Membership.EstadoVencida, statuses[expiredMembership.Id]);
        Assert.Equal(Membership.EstadoActiva, statuses[activeMembership.Id]);
        Assert.Equal(Membership.EstadoCancelada, statuses[cancelledMembership.Id]);

        var accessOnLastValidDay = await repository.TieneMembresiaVigentePorPersona(
            person.Id,
            new DateTimeOffset(2026, 3, 8, 8, 30, 0, TimeSpan.Zero),
            CancellationToken.None);
        var accessAfterExpiration = await repository.TieneMembresiaVigentePorPersona(
            person.Id,
            new DateTimeOffset(2026, 3, 9, 8, 30, 0, TimeSpan.Zero),
            CancellationToken.None);

        Assert.True(accessOnLastValidDay);
        Assert.False(accessAfterExpiration);

        member.Desactivar();
        context.Members.Update(member);
        await context.SaveChangesAsync();
        var accessAfterMemberDeactivation = await repository.TieneMembresiaVigentePorPersona(
            person.Id,
            new DateTimeOffset(2026, 3, 8, 8, 30, 0, TimeSpan.Zero),
            CancellationToken.None);

        Assert.False(accessAfterMemberDeactivation);
    }

    private static Membership CrearMembresia(
        Guid idSocio,
        MembershipPlan plan,
        DateOnly fechaInicio,
        bool cancelar = false)
    {
        var membership = Membership.Crear(
            idSocio,
            plan,
            null,
            fechaInicio,
            fechaInicio);

        if (cancelar)
            membership.Cancelar();

        return membership;
    }
}
