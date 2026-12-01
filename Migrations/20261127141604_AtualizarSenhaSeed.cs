using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projetoWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AtualizarSenhaSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "NumeroMatricula",
                keyValue: "2026002",
                column: "Senha",
                value: "1234");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "NumeroMatricula",
                keyValue: "PROF101",
                column: "Senha",
                value: "12345");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "NumeroMatricula",
                keyValue: "2026002",
                column: "Senha",
                value: "");

            migrationBuilder.UpdateData(
                table: "Usuarios",
                keyColumn: "NumeroMatricula",
                keyValue: "PROF101",
                column: "Senha",
                value: "");
        }
    }
}
