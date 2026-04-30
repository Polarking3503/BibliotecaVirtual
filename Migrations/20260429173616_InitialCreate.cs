using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BibliotecaVirtual.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Bancos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bancos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Perfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Perfiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Carpetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", nullable: false),
                    CarpetaPadreId = table.Column<int>(type: "INTEGER", nullable: true),
                    BancoId = table.Column<int>(type: "INTEGER", nullable: true),
                    EsSistema = table.Column<bool>(type: "INTEGER", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carpetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Carpetas_Bancos_BancoId",
                        column: x => x.BancoId,
                        principalTable: "Bancos",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Carpetas_Carpetas_CarpetaPadreId",
                        column: x => x.CarpetaPadreId,
                        principalTable: "Carpetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Correo = table.Column<string>(type: "TEXT", nullable: false),
                    NombreCompleto = table.Column<string>(type: "TEXT", nullable: false),
                    NombreUsuario = table.Column<string>(type: "TEXT", nullable: false),
                    PerfilId = table.Column<int>(type: "INTEGER", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreadoPor = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Correo);
                    table.ForeignKey(
                        name: "FK_Usuarios_Perfiles_PerfilId",
                        column: x => x.PerfilId,
                        principalTable: "Perfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Archivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nombre = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    RutaFisica = table.Column<string>(type: "TEXT", nullable: false),
                    CarpetaId = table.Column<int>(type: "INTEGER", nullable: false),
                    Extension = table.Column<string>(type: "TEXT", nullable: false),
                    Activo = table.Column<bool>(type: "INTEGER", nullable: false),
                    CreadoEn = table.Column<DateTime>(type: "TEXT", nullable: false),
                    CreadoPor = table.Column<string>(type: "TEXT", nullable: false),
                    EliminadoEn = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Archivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Archivos_Carpetas_CarpetaId",
                        column: x => x.CarpetaId,
                        principalTable: "Carpetas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialUsuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioCorreo = table.Column<string>(type: "TEXT", nullable: false),
                    Accion = table.Column<string>(type: "TEXT", nullable: false),
                    RealizadoPor = table.Column<string>(type: "TEXT", nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialUsuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialUsuarios_Usuarios_UsuarioCorreo",
                        column: x => x.UsuarioCorreo,
                        principalTable: "Usuarios",
                        principalColumn: "Correo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PermisosUsuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UsuarioCorreo = table.Column<string>(type: "TEXT", nullable: false),
                    PuedeCrearCarpetas = table.Column<bool>(type: "INTEGER", nullable: false),
                    PuedeCrearArchivos = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermisosUsuario", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PermisosUsuario_Usuarios_UsuarioCorreo",
                        column: x => x.UsuarioCorreo,
                        principalTable: "Usuarios",
                        principalColumn: "Correo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialArchivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ArchivoId = table.Column<int>(type: "INTEGER", nullable: false),
                    UsuarioCorreo = table.Column<string>(type: "TEXT", nullable: false),
                    Accion = table.Column<string>(type: "TEXT", nullable: false),
                    Fecha = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialArchivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialArchivos_Archivos_ArchivoId",
                        column: x => x.ArchivoId,
                        principalTable: "Archivos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Bancos",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Banco A" },
                    { 2, "Banco B" }
                });

            migrationBuilder.InsertData(
                table: "Carpetas",
                columns: new[] { "Id", "Activo", "BancoId", "CarpetaPadreId", "EsSistema", "Nombre" },
                values: new object[,]
                {
                    { 3, true, null, null, true, "Capacitaciones" },
                    { 4, true, null, null, true, "Comunicados" },
                    { 5, true, null, null, true, "Avisos" }
                });

            migrationBuilder.InsertData(
                table: "Perfiles",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Administración de Biblioteca" },
                    { 2, "Gerente de Universidad" },
                    { 3, "Asistente de Biblioteca" },
                    { 4, "Empleado" }
                });

            migrationBuilder.InsertData(
                table: "Carpetas",
                columns: new[] { "Id", "Activo", "BancoId", "CarpetaPadreId", "EsSistema", "Nombre" },
                values: new object[,]
                {
                    { 1, true, 1, null, true, "Banco A" },
                    { 2, true, 2, null, true, "Banco B" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Archivos_CarpetaId",
                table: "Archivos",
                column: "CarpetaId");

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_BancoId",
                table: "Carpetas",
                column: "BancoId");

            migrationBuilder.CreateIndex(
                name: "IX_Carpetas_CarpetaPadreId",
                table: "Carpetas",
                column: "CarpetaPadreId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialArchivos_ArchivoId",
                table: "HistorialArchivos",
                column: "ArchivoId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialUsuarios_UsuarioCorreo",
                table: "HistorialUsuarios",
                column: "UsuarioCorreo");

            migrationBuilder.CreateIndex(
                name: "IX_PermisosUsuario_UsuarioCorreo",
                table: "PermisosUsuario",
                column: "UsuarioCorreo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_PerfilId",
                table: "Usuarios",
                column: "PerfilId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistorialArchivos");

            migrationBuilder.DropTable(
                name: "HistorialUsuarios");

            migrationBuilder.DropTable(
                name: "PermisosUsuario");

            migrationBuilder.DropTable(
                name: "Archivos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Carpetas");

            migrationBuilder.DropTable(
                name: "Perfiles");

            migrationBuilder.DropTable(
                name: "Bancos");
        }
    }
}
