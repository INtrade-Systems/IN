using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class RetardosSalidas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RetardoEstado",
                table: "SalidaPersonal",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RetardoFecha",
                table: "SalidaPersonal",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RetardoNotas",
                table: "SalidaPersonal",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RetardoResueltoFecha",
                table: "SalidaPersonal",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RetardoResueltoPorId",
                table: "SalidaPersonal",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RetardoEstado",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "RetardoFecha",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "RetardoNotas",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "RetardoResueltoFecha",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "RetardoResueltoPorId",
                table: "SalidaPersonal");
        }
    }
}
