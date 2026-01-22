using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class PenalidadEntera : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "PenalidadPagoAnticipado",
                table: "ProductosPrestamos",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "PenalidadPagoAnticipadoEntero",
                table: "ProductosPrestamos",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TasaMoraEntero",
                table: "ProductosPrestamos",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PenalidadPagoAnticipadoEntero",
                table: "ProductosPrestamos");

            migrationBuilder.DropColumn(
                name: "TasaMoraEntero",
                table: "ProductosPrestamos");

            migrationBuilder.AlterColumn<decimal>(
                name: "PenalidadPagoAnticipado",
                table: "ProductosPrestamos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");
        }
    }
}
