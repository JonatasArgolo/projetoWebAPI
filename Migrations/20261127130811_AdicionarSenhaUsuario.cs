using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace projetoWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarSenhaUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Senha",
                table: "Usuarios",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Senha",
                table: "Usuarios");
        }
    }
}
