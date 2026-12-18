using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class UsuariosYSolicitudes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AprobadorRol",
                table: "SalidaPersonal",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "EstatusSolicitud",
                table: "SalidaPersonal",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Aprobada");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaResolucion",
                table: "SalidaPersonal",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaSolicitud",
                table: "SalidaPersonal",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ResueltaPorId",
                table: "SalidaPersonal",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SolicitanteId",
                table: "SalidaPersonal",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Notificacion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Mensaje = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Enlace = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Leida = table.Column<bool>(type: "bit", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Notificacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuario",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Correo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AreaPuesto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuario", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SalidaPersonal_EstatusSolicitud_AprobadorRol",
                table: "SalidaPersonal",
                columns: new[] { "EstatusSolicitud", "AprobadorRol" });

            migrationBuilder.CreateIndex(
                name: "IX_Notificacion_UsuarioId_Leida",
                table: "Notificacion",
                columns: new[] { "UsuarioId", "Leida" });

            migrationBuilder.CreateIndex(
                name: "IX_Usuario_Correo",
                table: "Usuario",
                column: "Correo",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Notificacion");

            migrationBuilder.DropTable(
                name: "Usuario");

            migrationBuilder.DropIndex(
                name: "IX_SalidaPersonal_EstatusSolicitud_AprobadorRol",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "AprobadorRol",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "EstatusSolicitud",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "FechaResolucion",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "FechaSolicitud",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "ResueltaPorId",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "SolicitanteId",
                table: "SalidaPersonal");
        }
    }
}
