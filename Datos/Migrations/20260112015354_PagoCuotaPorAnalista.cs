using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class PagoCuotaPorAnalista : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ComentariosPago",
                table: "Cuotas",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MetodoPago",
                table: "Cuotas",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PagadoPorAnalistaId",
                table: "Cuotas",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenciaPago",
                table: "Cuotas",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cuotas_PagadoPorAnalistaId",
                table: "Cuotas",
                column: "PagadoPorAnalistaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cuotas_Usuarios_PagadoPorAnalistaId",
                table: "Cuotas",
                column: "PagadoPorAnalistaId",
                principalTable: "Usuarios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cuotas_Usuarios_PagadoPorAnalistaId",
                table: "Cuotas");

            migrationBuilder.DropIndex(
                name: "IX_Cuotas_PagadoPorAnalistaId",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "ComentariosPago",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "MetodoPago",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "PagadoPorAnalistaId",
                table: "Cuotas");

            migrationBuilder.DropColumn(
                name: "ReferenciaPago",
                table: "Cuotas");
        }
    }
}
