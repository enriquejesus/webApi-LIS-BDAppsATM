using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ATM_WebApi_Intranet.BD_241.Migrations
{
    /// <inheritdoc />
    public partial class AddWorkflowTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CatEstatusMovimiento",
                columns: table => new
                {
                    IdEstatus = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEstatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Etapa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Activo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    Descripcion = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ColorHex = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CatEstatusMovimiento", x => x.IdEstatus);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoCostos",
                columns: table => new
                {
                    IdCosto = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    CostoMantenimientoPiezas = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoManoObra = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoSeguro = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoOperacional = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostoOperador = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Iva = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalGeneral = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ParcialmenteLiquidado = table.Column<bool>(type: "bit", nullable: false),
                    TotalmenteLiquidado = table.Column<bool>(type: "bit", nullable: false),
                    FechaLiquidacionParcial = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaLiquidacionTotal = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SaldoPendiente = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoPagado = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoCostos", x => x.IdCosto);
                    table.ForeignKey(
                        name: "FK_MovimientoCostos_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoDescuento",
                columns: table => new
                {
                    IdDescuento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    NumeroReferenciaRH = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaGeneracionRH = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdPersonalRH = table.Column<int>(type: "int", nullable: true),
                    NombrePersonalRH = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ComentarioRH = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    MontoDescuento = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ConceptoDescuento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    PeriodoNomina = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Aplicado = table.Column<bool>(type: "bit", nullable: false),
                    FechaAplicacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdPersonalLiquidaciones = table.Column<int>(type: "int", nullable: true),
                    NombrePersonalLiquidaciones = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ComentarioLiquidaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Estatus = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "(getdate())")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoDescuento", x => x.IdDescuento);
                    table.ForeignKey(
                        name: "FK_MovimientoDescuento_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoMantenimiento",
                columns: table => new
                {
                    IdMantenimiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    IdOpcionMantenimiento = table.Column<int>(type: "int", nullable: false),
                    Comentario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CostoPieza = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AtribuibleOperacion = table.Column<bool>(type: "bit", nullable: false),
                    CostoTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaMantenimiento = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    IdPersonalMantenimiento = table.Column<int>(type: "int", nullable: false),
                    NombrePersonalMantenimiento = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoMantenimiento", x => x.IdMantenimiento);
                    table.ForeignKey(
                        name: "FK_MovimientoMantenimiento_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoSeguro",
                columns: table => new
                {
                    IdSeguro = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    CostoEstimado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaSolicitud = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaAprobacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aprobado = table.Column<bool>(type: "bit", nullable: false),
                    IdPersonalGerenteCalidad = table.Column<int>(type: "int", nullable: true),
                    NombrePersonalGerenteCalidad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ComentarioGerente = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoSeguro", x => x.IdSeguro);
                    table.ForeignKey(
                        name: "FK_MovimientoSeguro_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoValidacionTrafico",
                columns: table => new
                {
                    IdValidacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    IncidenteConocido = table.Column<bool>(type: "bit", nullable: false),
                    ComentarioBreve = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EvidenciaCaptura = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
                    ValidacionFinalizada = table.Column<bool>(type: "bit", nullable: false),
                    FechaValidacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    IdPersonalTrafico = table.Column<int>(type: "int", nullable: false),
                    NombrePersonalTrafico = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoValidacionTrafico", x => x.IdValidacion);
                    table.ForeignKey(
                        name: "FK_MovimientoValidacionTrafico_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaldoGeneral",
                columns: table => new
                {
                    IdSaldo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdOperador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    IdUnidad = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    SaldoActual = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaldoPorCobrar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaldoPagado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    UltimoMovimientoReferencia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaldoGeneral", x => x.IdSaldo);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoBitacora",
                columns: table => new
                {
                    IdBitacora = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    IdEstatusAnterior = table.Column<int>(type: "int", nullable: false),
                    IdEstatusNuevo = table.Column<int>(type: "int", nullable: false),
                    IdPersonalResponsable = table.Column<int>(type: "int", nullable: false),
                    NombrePersonalResponsable = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    FechaCambio = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    Comentario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    EvidenciaBase64 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Motivo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DatosAdicionalesJson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoBitacora", x => x.IdBitacora);
                    table.ForeignKey(
                        name: "FK_MovimientoBitacora_CatEstatusMovimiento_IdEstatusAnterior",
                        column: x => x.IdEstatusAnterior,
                        principalTable: "CatEstatusMovimiento",
                        principalColumn: "IdEstatus",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientoBitacora_CatEstatusMovimiento_IdEstatusNuevo",
                        column: x => x.IdEstatusNuevo,
                        principalTable: "CatEstatusMovimiento",
                        principalColumn: "IdEstatus",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MovimientoBitacora_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoAbono",
                columns: table => new
                {
                    IdAbono = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    IdCosto = table.Column<int>(type: "int", nullable: true),
                    MontoAbonado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    FechaAbono = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    IdPersonalRegistro = table.Column<int>(type: "int", nullable: false),
                    NombrePersonalRegistro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Comentario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoAbono", x => x.IdAbono);
                    table.ForeignKey(
                        name: "FK_MovimientoAbono_MovimientoCostos_IdCosto",
                        column: x => x.IdCosto,
                        principalTable: "MovimientoCostos",
                        principalColumn: "IdCosto",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MovimientoAbono_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MovimientoActualizacionMonto",
                columns: table => new
                {
                    IdActualizacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    IdDescuento = table.Column<int>(type: "int", nullable: true),
                    IdPersonalAgente = table.Column<int>(type: "int", nullable: false),
                    NombrePersonalAgente = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MontoAnterior = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MontoNuevo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Concepto = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MotivoActualizacion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaActualizacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    EsConfirmacionFinal = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovimientoActualizacionMonto", x => x.IdActualizacion);
                    table.ForeignKey(
                        name: "FK_MovimientoActualizacionMonto_MovimientoDescuento_IdDescuento",
                        column: x => x.IdDescuento,
                        principalTable: "MovimientoDescuento",
                        principalColumn: "IdDescuento",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_MovimientoActualizacionMonto_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaldoMovimientoDetalle",
                columns: table => new
                {
                    IdDetalle = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdSaldo = table.Column<int>(type: "int", nullable: false),
                    IdMovimiento = table.Column<int>(type: "int", nullable: false),
                    MontoAfectado = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TipoAfectacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FechaAfectacion = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "(getdate())"),
                    Concepto = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaldoMovimientoDetalle", x => x.IdDetalle);
                    table.ForeignKey(
                        name: "FK_SaldoMovimientoDetalle_MovimientosPatio_IdMovimiento",
                        column: x => x.IdMovimiento,
                        principalTable: "MovimientosPatio",
                        principalColumn: "IdMovimiento",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaldoMovimientoDetalle_SaldoGeneral_IdSaldo",
                        column: x => x.IdSaldo,
                        principalTable: "SaldoGeneral",
                        principalColumn: "IdSaldo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoAbono_IdCosto",
                table: "MovimientoAbono",
                column: "IdCosto");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoAbono_IdMovimiento",
                table: "MovimientoAbono",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoActualizacionMonto_IdDescuento",
                table: "MovimientoActualizacionMonto",
                column: "IdDescuento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoActualizacionMonto_IdMovimiento",
                table: "MovimientoActualizacionMonto",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoBitacora_IdEstatusAnterior",
                table: "MovimientoBitacora",
                column: "IdEstatusAnterior");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoBitacora_IdEstatusNuevo",
                table: "MovimientoBitacora",
                column: "IdEstatusNuevo");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoBitacora_IdMovimiento",
                table: "MovimientoBitacora",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoCostos_IdMovimiento",
                table: "MovimientoCostos",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoDescuento_IdMovimiento",
                table: "MovimientoDescuento",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoDescuento_NumeroReferenciaRH",
                table: "MovimientoDescuento",
                column: "NumeroReferenciaRH");

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoMantenimiento_IdMovimiento",
                table: "MovimientoMantenimiento",
                column: "IdMovimiento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoSeguro_IdMovimiento",
                table: "MovimientoSeguro",
                column: "IdMovimiento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovimientoValidacionTrafico_IdMovimiento",
                table: "MovimientoValidacionTrafico",
                column: "IdMovimiento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaldoGeneral_IdOperador",
                table: "SaldoGeneral",
                column: "IdOperador");

            migrationBuilder.CreateIndex(
                name: "IX_SaldoGeneral_IdUnidad",
                table: "SaldoGeneral",
                column: "IdUnidad");

            migrationBuilder.CreateIndex(
                name: "IX_SaldoMovimientoDetalle_IdMovimiento",
                table: "SaldoMovimientoDetalle",
                column: "IdMovimiento");

            migrationBuilder.CreateIndex(
                name: "IX_SaldoMovimientoDetalle_IdSaldo",
                table: "SaldoMovimientoDetalle",
                column: "IdSaldo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovimientoAbono");

            migrationBuilder.DropTable(
                name: "MovimientoActualizacionMonto");

            migrationBuilder.DropTable(
                name: "MovimientoBitacora");

            migrationBuilder.DropTable(
                name: "MovimientoMantenimiento");

            migrationBuilder.DropTable(
                name: "MovimientoSeguro");

            migrationBuilder.DropTable(
                name: "MovimientoValidacionTrafico");

            migrationBuilder.DropTable(
                name: "SaldoMovimientoDetalle");

            migrationBuilder.DropTable(
                name: "MovimientoCostos");

            migrationBuilder.DropTable(
                name: "MovimientoDescuento");

            migrationBuilder.DropTable(
                name: "CatEstatusMovimiento");

            migrationBuilder.DropTable(
                name: "SaldoGeneral");
        }
    }
}
