using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoDio.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexesForVeiculosEUsuarios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Veiculos_Descricao",
                table: "Veiculos",
                column: "Descricao");

            migrationBuilder.CreateIndex(
                name: "IX_Veiculos_Marca",
                table: "Veiculos",
                column: "Marca");

            migrationBuilder.CreateIndex(
                name: "IX_Veiculos_Modelo",
                table: "Veiculos",
                column: "Modelo");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Veiculos_Descricao",
                table: "Veiculos");

            migrationBuilder.DropIndex(
                name: "IX_Veiculos_Marca",
                table: "Veiculos");

            migrationBuilder.DropIndex(
                name: "IX_Veiculos_Modelo",
                table: "Veiculos");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios");
        }
    }
}
