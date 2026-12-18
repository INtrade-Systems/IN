using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class EstadoFormatos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "FormatoRegistro",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "En proceso");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaTerminada",
                table: "FormatoRegistro",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Estado",
                table: "FormatoRegistro");

            migrationBuilder.DropColumn(
                name: "FechaTerminada",
                table: "FormatoRegistro");
        }
    }
}
