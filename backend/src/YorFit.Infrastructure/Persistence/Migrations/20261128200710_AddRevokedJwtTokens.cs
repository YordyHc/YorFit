using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YorFit.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddRevokedJwtTokens : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "token_revocado",
                columns: table => new
                {
                    id_token = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    fecha_expiracion = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_token_revocado", x => x.id_token);
                });

            migrationBuilder.CreateIndex(
                name: "IX_token_revocado_fecha_expiracion",
                table: "token_revocado",
                column: "fecha_expiracion");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "token_revocado");
        }
    }
}
