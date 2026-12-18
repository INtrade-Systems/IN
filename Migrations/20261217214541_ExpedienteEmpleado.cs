using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Evaluaciones.Migrations
{
    /// <inheritdoc />
    public partial class ExpedienteEmpleado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmpleadoId",
                table: "FormatoRegistro",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmpleadoId",
                table: "Evaluacion",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_FormatoRegistro_EmpleadoId",
                table: "FormatoRegistro",
                column: "EmpleadoId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluacion_EmpleadoId",
                table: "Evaluacion",
                column: "EmpleadoId");

            // Liga los documentos que ya existen con su usuario por nombre (sin importar mayúsculas, acentos ni espacios).
            migrationBuilder.Sql(@"UPDATE e SET EmpleadoId = u.Id FROM Evaluacion e JOIN Usuario u
  ON LTRIM(RTRIM(e.Colaborador)) COLLATE Latin1_General_CI_AI = LTRIM(RTRIM(u.Nombre)) COLLATE Latin1_General_CI_AI
  WHERE e.EmpleadoId IS NULL;");
            migrationBuilder.Sql(@"UPDATE f SET EmpleadoId = u.Id FROM FormatoRegistro f JOIN Usuario u
  ON LTRIM(RTRIM(f.Colaborador)) COLLATE Latin1_General_CI_AI = LTRIM(RTRIM(u.Nombre)) COLLATE Latin1_General_CI_AI
  WHERE f.EmpleadoId IS NULL;");
            migrationBuilder.Sql(@"UPDATE FormatoRegistro SET EmpleadoId = UsuarioId WHERE EmpleadoId IS NULL AND Tipo = 'FR-RH-002';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FormatoRegistro_EmpleadoId",
                table: "FormatoRegistro");

            migrationBuilder.DropIndex(
                name: "IX_Evaluacion_EmpleadoId",
                table: "Evaluacion");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "FormatoRegistro");

            migrationBuilder.DropColumn(
                name: "EmpleadoId",
                table: "Evaluacion");
        }
    }
}
