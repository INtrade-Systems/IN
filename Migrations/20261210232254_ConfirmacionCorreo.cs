using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class ConfirmacionCorreo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TokenConfirmacion",
                table: "Usuario",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "TokenExpira",
                table: "Usuario",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TokenConfirmacion",
                table: "Usuario");

            migrationBuilder.DropColumn(
                name: "TokenExpira",
                table: "Usuario");
        }
    }
}
