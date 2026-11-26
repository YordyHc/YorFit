using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using YorFit.Infrastructure.Persistence;

#nullable disable

namespace YorFit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261126090000_UseDateOnlyForCalendarDates")]
public partial class UseDateOnlyForCalendarDates : Migration
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.14")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);

        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Persons"
                ALTER COLUMN "FechaNacimiento" TYPE date
                USING ("FechaNacimiento" AT TIME ZONE 'UTC')::date;

            ALTER TABLE "Employees"
                ALTER COLUMN "FechaIngreso" TYPE date
                USING ("FechaIngreso" AT TIME ZONE 'UTC')::date;

            ALTER TABLE "Members"
                ALTER COLUMN "FechaIngreso" TYPE date
                USING ("FechaIngreso" AT TIME ZONE 'UTC')::date;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE "Persons"
                ALTER COLUMN "FechaNacimiento" TYPE timestamp with time zone
                USING ("FechaNacimiento"::timestamp AT TIME ZONE 'UTC');

            ALTER TABLE "Employees"
                ALTER COLUMN "FechaIngreso" TYPE timestamp with time zone
                USING ("FechaIngreso"::timestamp AT TIME ZONE 'UTC');

            ALTER TABLE "Members"
                ALTER COLUMN "FechaIngreso" TYPE timestamp with time zone
                USING ("FechaIngreso"::timestamp AT TIME ZONE 'UTC');
            """);
    }
}
