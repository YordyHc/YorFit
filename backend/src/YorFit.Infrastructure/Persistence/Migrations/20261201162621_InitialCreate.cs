using System;
using System.Net;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace YorFit.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Branchs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Codigo = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    zona_horaria = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    D_Distrito = table.Column<string>(type: "text", nullable: false),
                    D_Linea1 = table.Column<string>(type: "text", nullable: false),
                    D_Linea2 = table.Column<string>(type: "text", nullable: true),
                    D_Pais = table.Column<string>(type: "text", nullable: false),
                    D_Provincia = table.Column<string>(type: "text", nullable: false),
                    D_Referencia = table.Column<string>(type: "text", nullable: true),
                    T_CodigoPais = table.Column<string>(type: "text", nullable: false),
                    T_NumeroNacional = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branchs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Persons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombres = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Apellidos = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FechaNacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false),
                    D_Distrito = table.Column<string>(type: "text", nullable: false),
                    D_Linea1 = table.Column<string>(type: "text", nullable: false),
                    D_Linea2 = table.Column<string>(type: "text", nullable: true),
                    D_Pais = table.Column<string>(type: "text", nullable: false),
                    D_Provincia = table.Column<string>(type: "text", nullable: false),
                    D_Referencia = table.Column<string>(type: "text", nullable: true),
                    DI_Numero = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    DI_Tipo = table.Column<int>(type: "integer", nullable: false),
                    T_CodigoPais = table.Column<string>(type: "text", nullable: false),
                    T_NumeroNacional = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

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
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdPersona = table.Column<Guid>(type: "uuid", nullable: false),
                    Cargo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    FechaIngreso = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<bool>(type: "boolean", nullable: false),
                    SalaryAmount = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    SalaryCurrency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Persons_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdPersona = table.Column<Guid>(type: "uuid", nullable: false),
                    CodigoSocio = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    FechaIngreso = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Members_Persons_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdPersona = table.Column<Guid>(type: "uuid", nullable: false),
                    IdSede = table.Column<Guid>(type: "uuid", nullable: false),
                    IdRol = table.Column<Guid>(type: "uuid", nullable: false),
                    NombreUsuario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "character varying(254)", maxLength: 254, nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<bool>(type: "boolean", nullable: false),
                    RequiereCambioPassword = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Branchs_IdSede",
                        column: x => x.IdSede,
                        principalTable: "Branchs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Persons_IdPersona",
                        column: x => x.IdPersona,
                        principalTable: "Persons",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Users_Roles_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    IdEmpleado = table.Column<Guid>(type: "uuid", nullable: false),
                    Especialidad = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainers_Employees_IdEmpleado",
                        column: x => x.IdEmpleado,
                        principalTable: "Employees",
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
                    table.CheckConstraint("ck_membresia_estado", "estado IN ('ACTIVA', 'VENCIDA', 'CANCELADA')");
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
                name: "IX_Branchs_Codigo",
                table: "Branchs",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Branchs_Nombre",
                table: "Branchs",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_IdPersona",
                table: "Employees",
                column: "IdPersona");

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

            migrationBuilder.CreateIndex(
                name: "IX_Members_CodigoSocio",
                table: "Members",
                column: "CodigoSocio",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Members_IdPersona",
                table: "Members",
                column: "IdPersona");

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

            migrationBuilder.CreateIndex(
                name: "IX_Roles_Nombre",
                table: "Roles",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_token_revocado_fecha_expiracion",
                table: "token_revocado",
                column: "fecha_expiracion");

            migrationBuilder.CreateIndex(
                name: "IX_Trainers_IdEmpleado",
                table: "Trainers",
                column: "IdEmpleado");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdPersona",
                table: "Users",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdRol",
                table: "Users",
                column: "IdRol");

            migrationBuilder.CreateIndex(
                name: "IX_Users_IdSede",
                table: "Users",
                column: "IdSede");

            migrationBuilder.CreateIndex(
                name: "IX_Users_NombreUsuario",
                table: "Users",
                column: "NombreUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "auditoria");

            migrationBuilder.DropTable(
                name: "envio_credencial");

            migrationBuilder.DropTable(
                name: "membresia_promocion");

            migrationBuilder.DropTable(
                name: "promocion_plan");

            migrationBuilder.DropTable(
                name: "token_revocado");

            migrationBuilder.DropTable(
                name: "Trainers");

            migrationBuilder.DropTable(
                name: "membresia");

            migrationBuilder.DropTable(
                name: "promocion");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "plan");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Branchs");

            migrationBuilder.DropTable(
                name: "Persons");

            migrationBuilder.DropTable(
                name: "Roles");
        }
    }
}
