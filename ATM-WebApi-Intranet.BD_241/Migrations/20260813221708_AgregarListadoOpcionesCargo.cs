using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ATM_WebApi_Intranet.BD_241.Migrations
{
    /// <inheritdoc />
    public partial class AgregarListadoOpcionesCargo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ListadoOpcionesCargo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    descripcion_opcion = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    fecha_creacion = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    fecha_actualizacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListadoOpcionesCargo", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ListadoOpcionesCargo");
        }
    }
}
