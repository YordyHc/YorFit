using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using YorFit.Infrastructure.Persistence;

#nullable disable

namespace YorFit.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261201164000_AutoAssignMemberCodeAndTimestamp")]
public partial class AutoAssignMemberCodeAndTimestamp : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateSequence<long>(
            name: "MemberCodeSequence",
            startValue: 100L);

        migrationBuilder.Sql(
            """
            SELECT setval(
                '"MemberCodeSequence"',
                GREATEST(
                    COALESCE(
                        MAX(CASE
                            WHEN "CodigoSocio" ~ '^[0-9]{1,18}$' THEN "CodigoSocio"::bigint
                        END),
                        99),
                    99),
                true)
            FROM "Members";
            """);

        migrationBuilder.Sql(
            """
            ALTER TABLE "Members"
            ALTER COLUMN "FechaIngreso" TYPE timestamp with time zone
            USING "FechaIngreso"::timestamp AT TIME ZONE 'UTC';
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            ALTER TABLE "Members"
            ALTER COLUMN "FechaIngreso" TYPE date
            USING ("FechaIngreso" AT TIME ZONE 'UTC')::date;
            """);

        migrationBuilder.DropSequence(name: "MemberCodeSequence");
    }
}
