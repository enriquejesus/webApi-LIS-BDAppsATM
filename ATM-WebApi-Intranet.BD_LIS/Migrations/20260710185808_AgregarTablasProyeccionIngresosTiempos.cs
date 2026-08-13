using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ATM_WebApi_Intranet.BD_LIS.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTablasProyeccionIngresosTiempos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "INGRESOS_TOTAL",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    Importe = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_INGRESOS_TOTAL", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PROYECCION_MES",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Mes = table.Column<int>(type: "int", nullable: false),
                    IdCliente = table.Column<int>(type: "int", nullable: false),
                    NoViajeProyectado = table.Column<int>(type: "int", nullable: false),
                    NoEquipoProyectado = table.Column<int>(type: "int", nullable: false),
                    ImporteProyectado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    ViajesProgramados = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROYECCION_MES", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TIEMPOS_REALES_RUTA",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdRuta = table.Column<int>(type: "int", nullable: false),
                    T1Inferior = table.Column<int>(name: "T1-Inferior", type: "int", nullable: false),
                    T1Superior = table.Column<int>(name: "T1-Superior", type: "int", nullable: false),
                    T2Inferior = table.Column<int>(name: "T2-Inferior", type: "int", nullable: false),
                    T2Superior = table.Column<int>(name: "T2-Superior", type: "int", nullable: false),
                    T3Inferior = table.Column<int>(name: "T3-Inferior", type: "int", nullable: false),
                    T3Superior = table.Column<int>(name: "T3-Superior", type: "int", nullable: false),
                    T4Inferior = table.Column<int>(name: "T4-Inferior", type: "int", nullable: false),
                    T4Superior = table.Column<int>(name: "T4-Superior", type: "int", nullable: false),
                    T5Inferior = table.Column<int>(name: "T5-Inferior", type: "int", nullable: false),
                    T5Superior = table.Column<int>(name: "T5-Superior", type: "int", nullable: false),
                    T6Inferior = table.Column<int>(name: "T6-Inferior", type: "int", nullable: false),
                    T6Superior = table.Column<int>(name: "T6-Superior", type: "int", nullable: false),
                    T7Inferior = table.Column<int>(name: "T7-Inferior", type: "int", nullable: false),
                    T7Superior = table.Column<int>(name: "T7-Superior", type: "int", nullable: false),
                    T8Inferior = table.Column<int>(name: "T8-Inferior", type: "int", nullable: false),
                    T8Superior = table.Column<int>(name: "T8-Superior", type: "int", nullable: false),
                    TiempoTotal = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TIEMPOS_REALES_RUTA", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "INGRESOS_TOTAL");

            migrationBuilder.DropTable(
                name: "PROYECCION_MES");

            migrationBuilder.DropTable(
                name: "TIEMPOS_REALES_RUTA");
        }
    }
}
