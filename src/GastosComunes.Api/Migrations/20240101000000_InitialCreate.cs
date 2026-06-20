using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace GastosComunes.Api.Migrations;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0022")]
public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Categorias",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Nombre = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Descripcion = table.Column<string>(type: "TEXT", nullable: true),
                Activa = table.Column<bool>(type: "INTEGER", nullable: false),
                Color = table.Column<string>(type: "TEXT", nullable: false, defaultValue: "#6B7280")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Categorias", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Unidades",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Numero = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                Piso = table.Column<int>(type: "INTEGER", nullable: true),
                PropietarioNombre = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                PropietarioEmail = table.Column<string>(type: "TEXT", nullable: true),
                PropietarioTelefono = table.Column<string>(type: "TEXT", nullable: true),
                Activa = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Unidades", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GastosComunes",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Descripcion = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                Monto = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                FechaEmision = table.Column<DateTime>(type: "TEXT", nullable: false),
                FechaVencimiento = table.Column<DateTime>(type: "TEXT", nullable: false),
                FechaPago = table.Column<DateTime>(type: "TEXT", nullable: true),
                Estado = table.Column<int>(type: "INTEGER", nullable: false),
                Notas = table.Column<string>(type: "TEXT", nullable: true),
                CategoriaId = table.Column<int>(type: "INTEGER", nullable: false),
                UnidadId = table.Column<int>(type: "INTEGER", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GastosComunes", x => x.Id);
                table.ForeignKey(
                    name: "FK_GastosComunes_Categorias_CategoriaId",
                    column: x => x.CategoriaId,
                    principalTable: "Categorias",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_GastosComunes_Unidades_UnidadId",
                    column: x => x.UnidadId,
                    principalTable: "Unidades",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_GastosComunes_CategoriaId",
            table: "GastosComunes",
            column: "CategoriaId");

        migrationBuilder.CreateIndex(
            name: "IX_GastosComunes_UnidadId",
            table: "GastosComunes",
            column: "UnidadId");

        migrationBuilder.CreateIndex(
            name: "IX_Unidades_Numero",
            table: "Unidades",
            column: "Numero",
            unique: true);

        migrationBuilder.InsertData(
            table: "Categorias",
            columns: new[] { "Id", "Activa", "Descripcion", "Nombre", "Color" },
            values: new object[,]
            {
                { 1, true, "Gastos de mantenimiento general",     "Mantención",        "#3B82F6" },
                { 2, true, "Servicios de aseo y limpieza",        "Limpieza",          "#10B981" },
                { 3, true, "Servicios de seguridad y vigilancia", "Seguridad",         "#F59E0B" },
                { 4, true, "Agua, luz y gas de áreas comunes",    "Servicios Básicos", "#8B5CF6" },
                { 5, true, "Gastos administrativos del edificio", "Administración",    "#EC4899" }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "GastosComunes");
        migrationBuilder.DropTable(name: "Unidades");
        migrationBuilder.DropTable(name: "Categorias");
    }
}
