using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class ProductosYAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<decimal>(
                name: "TasaMora",
                table: "ProductosPrestamos",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TasaInteres",
                table: "ProductosPrestamos",
                type: "decimal(18,4)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<bool>(
                name: "EsProductoBase",
                table: "ProductosPrestamos",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaCreacion",
                table: "ProductosPrestamos",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaModificacion",
                table: "ProductosPrestamos",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ModificadoPorUsuarioId",
                table: "ProductosPrestamos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TipoPago",
                table: "ProductosPrestamos",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AuditoriasProductos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoPrestamoId = table.Column<int>(type: "int", nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    TipoCambio = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CampoModificado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ValorAnterior = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ValorNuevo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DireccionIP = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditoriasProductos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditoriasProductos_ProductosPrestamos_ProductoPrestamoId",
                        column: x => x.ProductoPrestamoId,
                        principalTable: "ProductosPrestamos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AuditoriasProductos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriasProductos_ProductoPrestamoId",
                table: "AuditoriasProductos",
                column: "ProductoPrestamoId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditoriasProductos_UsuarioId",
                table: "AuditoriasProductos",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditoriasProductos");

            migrationBuilder.DropColumn(
                name: "EsProductoBase",
                table: "ProductosPrestamos");

            migrationBuilder.DropColumn(
                name: "FechaCreacion",
                table: "ProductosPrestamos");

            migrationBuilder.DropColumn(
                name: "FechaModificacion",
                table: "ProductosPrestamos");

            migrationBuilder.DropColumn(
                name: "ModificadoPorUsuarioId",
                table: "ProductosPrestamos");

            migrationBuilder.DropColumn(
                name: "TipoPago",
                table: "ProductosPrestamos");

            migrationBuilder.AlterColumn<decimal>(
                name: "TasaMora",
                table: "ProductosPrestamos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");

            migrationBuilder.AlterColumn<decimal>(
                name: "TasaInteres",
                table: "ProductosPrestamos",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,4)");
        }
    }
}
