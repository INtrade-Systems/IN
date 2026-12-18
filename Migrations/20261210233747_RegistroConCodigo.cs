using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class RegistroConCodigo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TokenExpira",
                table: "Usuario",
                newName: "RestablecerVence");

            migrationBuilder.RenameColumn(
                name: "TokenConfirmacion",
                table: "Usuario",
                newName: "CodigoRestablecer");

            migrationBuilder.AddColumn<string>(
                name: "CodigoConfirmacion",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CodigoVence",
                table: "Usuario",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Confirmado",
                table: "Usuario",
                type: "bit",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CodigoConfirmacion",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "CodigoVence",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "Confirmado",
                table: "Usuario");

            migrationBuilder.RenameColumn(
                name: "RestablecerVence",
                table: "Usuario",
                newName: "TokenExpira");

            migrationBuilder.RenameColumn(
                name: "CodigoRestablecer",
                table: "Usuario",
                newName: "TokenConfirmacion");
        }
    }
}
