using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BibliotecaVirtual.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Correo", "Activo", "CreadoEn", "CreadoPor", "NombreCompleto", "NombreUsuario", "PerfilId" },
                values: new object[] { "admin@biblioteca.com", true, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "sistema", "Administrador", "admin", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Correo",
                keyValue: "admin@biblioteca.com");
        }
    }
}
