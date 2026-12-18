using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class EstadoYTiempoSolicitado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiferenciaMin",
                table: "SalidaPersonal",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "SalidaPersonal",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "HoraEstimadaRegreso",
                table: "SalidaPersonal",
                type: "time(0)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TiempoSolicitadoMin",
                table: "SalidaPersonal",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ClasificacionFinal",
                table: "Evaluacion",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Evaluacion",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Borrador");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaTerminada",
                table: "Evaluacion",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "NuevoSueldoFinal",
                table: "Evaluacion",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodoDesdeFinal",
                table: "Evaluacion",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PeriodoHastaFinal",
                table: "Evaluacion",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TotalFinal",
                table: "Evaluacion",
                type: "decimal(9,2)",
                precision: 9,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DiferenciaMin",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "HoraEstimadaRegreso",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "TiempoSolicitadoMin",
                table: "SalidaPersonal");

            migrationBuilder.DropColumn(
                name: "ClasificacionFinal",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "FechaTerminada",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "NuevoSueldoFinal",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "PeriodoDesdeFinal",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "PeriodoHastaFinal",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "TotalFinal",
                table: "Evaluacion");
        }
    }
}
