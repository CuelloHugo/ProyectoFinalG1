using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Datos.Migrations
{
    /// <inheritdoc />
    public partial class MejorasSoporte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "TicketsSoporte",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "Asunto",
                table: "TicketsSoporte",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "AnalistaAsignadoId",
                table: "TicketsSoporte",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Categoria",
                table: "TicketsSoporte",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaUltimoMensaje",
                table: "TicketsSoporte",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Prioridad",
                table: "TicketsSoporte",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Mensaje",
                table: "MensajesSoporte",
                type: "nvarchar(2000)",
                maxLength: 2000,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaLectura",
                table: "MensajesSoporte",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Leido",
                table: "MensajesSoporte",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_TicketsSoporte_AnalistaAsignadoId",
                table: "TicketsSoporte",
                column: "AnalistaAsignadoId");

            migrationBuilder.AddForeignKey(
                name: "FK_TicketsSoporte_Usuarios_AnalistaAsignadoId",
                table: "TicketsSoporte",
                column: "AnalistaAsignadoId",
                principalTable: "Usuarios",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TicketsSoporte_Usuarios_AnalistaAsignadoId",
                table: "TicketsSoporte");

            migrationBuilder.DropIndex(
                name: "IX_TicketsSoporte_AnalistaAsignadoId",
                table: "TicketsSoporte");

            migrationBuilder.DropColumn(
                name: "AnalistaAsignadoId",
                table: "TicketsSoporte");

            migrationBuilder.DropColumn(
                name: "Categoria",
                table: "TicketsSoporte");

            migrationBuilder.DropColumn(
                name: "FechaUltimoMensaje",
                table: "TicketsSoporte");

            migrationBuilder.DropColumn(
                name: "Prioridad",
                table: "TicketsSoporte");

            migrationBuilder.DropColumn(
                name: "FechaLectura",
                table: "MensajesSoporte");

            migrationBuilder.DropColumn(
                name: "Leido",
                table: "MensajesSoporte");

            migrationBuilder.AlterColumn<string>(
                name: "Estado",
                table: "TicketsSoporte",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "Asunto",
                table: "TicketsSoporte",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "Mensaje",
                table: "MensajesSoporte",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(2000)",
                oldMaxLength: 2000);
        }
    }
}
