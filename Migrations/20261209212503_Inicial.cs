using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evaluacion",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ColaboradorId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Colaborador = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Puesto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Departamento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JefeInmediato = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaIngreso = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaEvaluacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Evidencias = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Logros = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AreasOportunidad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Capacitacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SueldoActual = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    UltimoAjuste = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Tabulador = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EquidadRevisada = table.Column<bool>(type: "bit", nullable: true),
                    IncrementoPct = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: true),
                    MontoPropuesto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    DisponibilidadPresupuestal = table.Column<bool>(type: "bit", nullable: true),
                    Recomendacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MesesRevaluar = table.Column<int>(type: "int", nullable: true),
                    Justificacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Resolucion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IncrementoAutorizado = table.Column<decimal>(type: "decimal(9,2)", precision: 9, scale: 2, nullable: true),
                    FechaEfectiva = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaRetroalimentacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcuseNombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcuseFecha = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluacion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EvaluacionFactor",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Peso = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Indicadores = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Calif = table.Column<int>(type: "int", nullable: true),
                    EvaluacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionFactor", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluacionFactor_Evaluacion_EvaluacionId",
                        column: x => x.EvaluacionId,
                        principalTable: "Evaluacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EvaluacionFirma",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EvaluacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionFirma", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluacionFirma_Evaluacion_EvaluacionId",
                        column: x => x.EvaluacionId,
                        principalTable: "Evaluacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EvaluacionObjetivo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Meta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EvaluacionId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvaluacionObjetivo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EvaluacionObjetivo_Evaluacion_EvaluacionId",
                        column: x => x.EvaluacionId,
                        principalTable: "Evaluacion",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EvaluacionFactor_EvaluacionId",
                table: "EvaluacionFactor",
                column: "EvaluacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluacionFirma_EvaluacionId",
                table: "EvaluacionFirma",
                column: "EvaluacionId");

            migrationBuilder.CreateIndex(
                name: "IX_EvaluacionObjetivo_EvaluacionId",
                table: "EvaluacionObjetivo",
                column: "EvaluacionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EvaluacionFactor");

            migrationBuilder.DropTable(
                name: "EvaluacionFirma");

            migrationBuilder.DropTable(
                name: "EvaluacionObjetivo");

            migrationBuilder.DropTable(
                name: "Evaluacion");
        }
    }
}
