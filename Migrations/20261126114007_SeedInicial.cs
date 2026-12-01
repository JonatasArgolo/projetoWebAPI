using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace projetoWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "NumeroMatricula", "Departamento", "Disciplinas", "Nome", "Vinculo" },
                values: new object[,]
                {
                    { "2026002", "Ciência da Computação", "[\"Algoritmos\",\"Banco de Dados\"]", "Julia Nery", "Aluno" },
                    { "PROF101", "Departamento de Exatas", "[\"C\\u00E1lculo I\",\"\\u00C1lgebra Linear\"]", "Carlos Souza", "Professor" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "NumeroMatricula",
                keyValue: "2026002");

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "NumeroMatricula",
                keyValue: "PROF101");
        }
    }
}
