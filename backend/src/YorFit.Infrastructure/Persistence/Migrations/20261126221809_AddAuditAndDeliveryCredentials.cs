using System;
using System.Net;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YorFit.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditAndDeliveryCredentials : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "auditoria",
                columns: table => new
                {
                    id_auditoria = table.Column<Guid>(type: "uuid", nullable: false),
                    id_usuario = table.Column<Guid>(type: "uuid", nullable: true),
                    accion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    entidad = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    id_registro = table.Column<Guid>(type: "uuid", nullable: true),
                    detalle = table.Column<string>(type: "jsonb", nullable: true),
                    fecha_hora = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    direccion_ip = table.Column<IPAddress>(type: "inet", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_auditoria", x => x.id_auditoria);
                    table.ForeignKey(
                        name: "FK_auditoria_Users_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "envio_credencial",
                columns: table => new
                {
                    id_envio = table.Column<Guid>(type: "uuid", nullable: false),
                    id_usuario = table.Column<Guid>(type: "uuid", nullable: false),
                    canal = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    intentos = table.Column<int>(type: "integer", nullable: false),
                    fecha_intento = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    fecha_envio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    codigo_error = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_envio_credencial", x => x.id_envio);
                    table.ForeignKey(
                        name: "FK_envio_credencial_Users_id_usuario",
                        column: x => x.id_usuario,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_auditoria_entidad",
                table: "auditoria",
                column: "entidad");

            migrationBuilder.CreateIndex(
                name: "IX_auditoria_fecha_hora",
                table: "auditoria",
                column: "fecha_hora");

            migrationBuilder.CreateIndex(
                name: "IX_auditoria_id_registro",
                table: "auditoria",
                column: "id_registro");

            migrationBuilder.CreateIndex(
                name: "IX_auditoria_id_usuario",
                table: "auditoria",
                column: "id_usuario");

            migrationBuilder.CreateIndex(
                name: "IX_envio_credencial_estado",
                table: "envio_credencial",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_envio_credencial_fecha_intento",
                table: "envio_credencial",
                column: "fecha_intento");

            migrationBuilder.CreateIndex(
                name: "IX_envio_credencial_id_usuario",
                table: "envio_credencial",
                column: "id_usuario");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auditoria");

            migrationBuilder.DropTable(
                name: "envio_credencial");
        }
    }
}
