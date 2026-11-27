using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YorFit.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMembresiasYPlanes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "plan",
                columns: table => new
                {
                    id_plan = table.Column<Guid>(type: "uuid", nullable: false),
                    id_sede = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    duracion_valor = table.Column<int>(type: "integer", nullable: false),
                    unidad_duracion = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    estado = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    precio = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda_precio = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_plan", x => x.id_plan);
                    table.CheckConstraint("ck_plan_duracion_valor", "duracion_valor > 0");
                    table.CheckConstraint("ck_plan_estado", "estado IN ('ACTIVO', 'INACTIVO')");
                    table.CheckConstraint("ck_plan_precio", "precio >= 0 AND char_length(moneda_precio) = 3");
                    table.CheckConstraint("ck_plan_unidad_duracion", "unidad_duracion IN ('DIAS', 'SEMANAS', 'MESES')");
                    table.ForeignKey(
                        name: "FK_plan_Branchs_id_sede",
                        column: x => x.id_sede,
                        principalTable: "Branchs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "promocion",
                columns: table => new
                {
                    id_promocion = table.Column<Guid>(type: "uuid", nullable: false),
                    id_sede = table.Column<Guid>(type: "uuid", nullable: false),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    tipo_descuento = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    valor_descuento = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda_descuento = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: false),
                    estado = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    creado_por = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_promocion", x => x.id_promocion);
                    table.CheckConstraint("ck_promocion_estado", "estado IN ('ACTIVO', 'INACTIVO')");
                    table.CheckConstraint("ck_promocion_tipo_valor", "(tipo_descuento = 'PORCENTAJE' AND valor_descuento > 0 AND valor_descuento <= 100 AND moneda_descuento IS NULL) OR (tipo_descuento = 'MONTO_FIJO' AND valor_descuento > 0 AND char_length(moneda_descuento) = 3)");
                    table.CheckConstraint("ck_promocion_vigencia", "fecha_fin >= fecha_inicio");
                    table.ForeignKey(
                        name: "FK_promocion_Branchs_id_sede",
                        column: x => x.id_sede,
                        principalTable: "Branchs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_promocion_Users_creado_por",
                        column: x => x.creado_por,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "membresia",
                columns: table => new
                {
                    id_membresia = table.Column<Guid>(type: "uuid", nullable: false),
                    id_socio = table.Column<Guid>(type: "uuid", nullable: false),
                    id_plan = table.Column<Guid>(type: "uuid", nullable: false),
                    id_membresia_anterior = table.Column<Guid>(type: "uuid", nullable: true),
                    fecha_compra = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: false),
                    estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    descuento_total = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda_descuento_total = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    precio_base = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda_precio_base = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    precio_final = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda_precio_final = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_membresia", x => x.id_membresia);
                    table.CheckConstraint("ck_membresia_estado", "estado IN ('PENDIENTE', 'ACTIVA', 'VENCIDA', 'CANCELADA')");
                    table.CheckConstraint("ck_membresia_importes", "precio_base >= 0 AND descuento_total >= 0 AND descuento_total <= precio_base AND precio_final = precio_base - descuento_total AND moneda_precio_base = moneda_descuento_total AND moneda_precio_base = moneda_precio_final AND char_length(moneda_precio_base) = 3");
                    table.CheckConstraint("ck_membresia_vigencia", "fecha_fin >= fecha_inicio");
                    table.ForeignKey(
                        name: "FK_membresia_Members_id_socio",
                        column: x => x.id_socio,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_membresia_membresia_id_membresia_anterior",
                        column: x => x.id_membresia_anterior,
                        principalTable: "membresia",
                        principalColumn: "id_membresia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_membresia_plan_id_plan",
                        column: x => x.id_plan,
                        principalTable: "plan",
                        principalColumn: "id_plan",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "promocion_plan",
                columns: table => new
                {
                    id_promocion = table.Column<Guid>(type: "uuid", nullable: false),
                    id_plan = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_promocion_plan", x => new { x.id_promocion, x.id_plan });
                    table.ForeignKey(
                        name: "FK_promocion_plan_plan_id_plan",
                        column: x => x.id_plan,
                        principalTable: "plan",
                        principalColumn: "id_plan",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_promocion_plan_promocion_id_promocion",
                        column: x => x.id_promocion,
                        principalTable: "promocion",
                        principalColumn: "id_promocion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "membresia_promocion",
                columns: table => new
                {
                    id_membresia = table.Column<Guid>(type: "uuid", nullable: false),
                    id_promocion = table.Column<Guid>(type: "uuid", nullable: false),
                    descuento_aplicado = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    moneda_descuento_aplicado = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_membresia_promocion", x => new { x.id_membresia, x.id_promocion });
                    table.CheckConstraint("ck_membresia_promocion_descuento", "descuento_aplicado > 0 AND char_length(moneda_descuento_aplicado) = 3");
                    table.ForeignKey(
                        name: "FK_membresia_promocion_membresia_id_membresia",
                        column: x => x.id_membresia,
                        principalTable: "membresia",
                        principalColumn: "id_membresia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_membresia_promocion_promocion_id_promocion",
                        column: x => x.id_promocion,
                        principalTable: "promocion",
                        principalColumn: "id_promocion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_membresia_estado",
                table: "membresia",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_membresia_id_membresia_anterior",
                table: "membresia",
                column: "id_membresia_anterior");

            migrationBuilder.CreateIndex(
                name: "IX_membresia_id_plan",
                table: "membresia",
                column: "id_plan");

            migrationBuilder.CreateIndex(
                name: "IX_membresia_id_socio_fecha_inicio",
                table: "membresia",
                columns: new[] { "id_socio", "fecha_inicio" });

            migrationBuilder.CreateIndex(
                name: "IX_membresia_promocion_id_promocion",
                table: "membresia_promocion",
                column: "id_promocion");

            migrationBuilder.CreateIndex(
                name: "IX_plan_estado",
                table: "plan",
                column: "estado");

            migrationBuilder.CreateIndex(
                name: "IX_plan_id_sede",
                table: "plan",
                column: "id_sede");

            migrationBuilder.CreateIndex(
                name: "IX_promocion_creado_por",
                table: "promocion",
                column: "creado_por");

            migrationBuilder.CreateIndex(
                name: "IX_promocion_estado_fecha_inicio_fecha_fin",
                table: "promocion",
                columns: new[] { "estado", "fecha_inicio", "fecha_fin" });

            migrationBuilder.CreateIndex(
                name: "IX_promocion_id_sede",
                table: "promocion",
                column: "id_sede");

            migrationBuilder.CreateIndex(
                name: "IX_promocion_plan_id_plan",
                table: "promocion_plan",
                column: "id_plan");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "membresia_promocion");

            migrationBuilder.DropTable(
                name: "promocion_plan");

            migrationBuilder.DropTable(
                name: "membresia");

            migrationBuilder.DropTable(
                name: "promocion");

            migrationBuilder.DropTable(
                name: "plan");
        }
    }
}
