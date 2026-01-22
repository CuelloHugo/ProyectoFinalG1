using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <summary>
    /// Migración para agregar las columnas de fechas faltantes a la tabla Cuotas
    /// 
    /// PROBLEMA:
    /// - El modelo EF Core define FechaVencimiento, FechaPagoReal y FechaUltimoCalculoMora
    /// - La base de datos NO tiene estas columnas
    /// - Esto causa: "Invalid column name 'FechaVencimiento'"
    /// 
    /// SOLUCIÓN:
    /// - Agregar las columnas de fecha faltantes
    /// - Usar valores por defecto sensatos
    /// - Sincronizar modelo y base de datos
    /// </summary>
    public partial class AgregarFechaVencimientoACuotas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
       // Verificar y agregar FechaVencimiento
            migrationBuilder.AddColumn<DateTime>(
          name: "FechaVencimiento",
  table: "Cuotas",
    type: "datetime2",
            nullable: false,
            defaultValue: new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Utc));

            // Verificar y agregar FechaPagoReal (nullable)
  migrationBuilder.AddColumn<DateTime>(
     name: "FechaPagoReal",
              table: "Cuotas",
         type: "datetime2",
   nullable: true);

         // Verificar y agregar FechaUltimoCalculoMora (nullable)
            migrationBuilder.AddColumn<DateTime>(
          name: "FechaUltimoCalculoMora",
        table: "Cuotas",
           type: "datetime2",
         nullable: true);
 }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
   // En caso de reversión, eliminar las columnas
      migrationBuilder.DropColumn(
    name: "FechaVencimiento",
       table: "Cuotas");

 migrationBuilder.DropColumn(
       name: "FechaPagoReal",
     table: "Cuotas");

    migrationBuilder.DropColumn(
     name: "FechaUltimoCalculoMora",
        table: "Cuotas");
        }
    }
}
