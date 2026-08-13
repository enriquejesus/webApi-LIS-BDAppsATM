using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionPreliq
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public int CantViajes { get; set; }

    public int IdPersonal { get; set; }

    public int? KmsUnidad { get; set; }

    public int? KmsReal { get; set; }

    public int? HrsUnidad1 { get; set; }

    public int? HrsReal1 { get; set; }

    public int? HrsUnidad2 { get; set; }

    public DateTime? FechaLectura { get; set; }

    public int? HrsReal2 { get; set; }

    public int? TransferNomina { get; set; }

    public decimal MontoDAnticipo { get; set; }

    public decimal MontoGastos { get; set; }

    public decimal MontoGastosIva { get; set; }

    public decimal MontoPago { get; set; }

    public decimal MontoSueldo { get; set; }

    public DateTime FechaLiquidacion { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? Comentarios { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaPago { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public string? RendEsp { get; set; }

    public string? Thermo1 { get; set; }

    public string? Tipocmbthermo1 { get; set; }

    public string LiqCargado { get; set; } = null!;

    public string? Thermo2 { get; set; }

    public string LiqVariosViajes { get; set; } = null!;

    public string? Tipocmbthermo2 { get; set; }

    public string Gastos { get; set; } = null!;

    public string StatusLiq { get; set; } = null!;

    public string Diferencia { get; set; } = null!;

    public string? SaldoTanque { get; set; }

    public int? TipoLiquidacion { get; set; }

    public string? NoPoliza { get; set; }

    public int? KmsOperador { get; set; }

    public decimal? MontoPagosueldo { get; set; }

    public int? KmsViaje { get; set; }

    public int? IdCheque { get; set; }

    public int IdAreapago { get; set; }

    public string IdUnidad { get; set; } = null!;

    public int DiasViaje { get; set; }

    public int Dias { get; set; }

    public decimal? Toneladas { get; set; }

    public decimal? MontoNoafecta { get; set; }

    public decimal? MontoTipoCambioDia { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public decimal? FleteLiquidacion { get; set; }

    public decimal? MontoTipoCambioDlls { get; set; }

    public int? LocalForaneo { get; set; }

    public decimal? FactorSueldodiario { get; set; }

    public decimal? FactorSeptimodia { get; set; }

    public int? Desgpercoing { get; set; }

    public int? LiqEcm { get; set; }

    public int? LiqEcmK { get; set; }

    public int? IdPrestamo { get; set; }

    public decimal MontoSueldoBruto { get; set; }

    public int? ReciboFiscal { get; set; }

    public decimal? MontoSueldoFijo { get; set; }

    public decimal? MontoSueldoConv { get; set; }

    public DateTime? FechaIniPeriodo { get; set; }

    public DateTime? FechaFinPeriodo { get; set; }

    public int? HabilitaPeriodo { get; set; }

    public int? KmsFinales { get; set; }

    public DateTime? FechaAceptacion { get; set; }

    public decimal? SueldoGarantia { get; set; }

    public decimal? UtilidadBruta { get; set; }

    public decimal? Comision { get; set; }

    public decimal? GastosGarantia { get; set; }

    public int? IdTipoMoneda { get; set; }

    public int? IdTipoOperacion { get; set; }

    public int IdCompania { get; set; }

    public int IdCompaniaOp { get; set; }

    public int? AvisoPago { get; set; }

    public decimal? PrecioDieselPto { get; set; }

    public int? BonoManejo { get; set; }

    public decimal? MontoSueldoCaja { get; set; }

    public decimal? MontoSueldoBanco { get; set; }

    public decimal? MontoSueldobase { get; set; }

    public decimal? MontoConceptosDescto { get; set; }

    public int? IdCheque2 { get; set; }

    public decimal? MontoPagoBase { get; set; }

    public decimal? MontoAntClasif { get; set; }

    public int? IdPrestamoTransfer { get; set; }

    public int? IdBasectrocosto { get; set; }

    public string? NumLiq { get; set; }

    public decimal? MontoAdeudos { get; set; }

    public decimal? MontoGastosRet { get; set; }

    public string? ProtocoloSeguridad { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdAcepto { get; set; }

    public string? IdCancelo { get; set; }

    public int TipoSaldoliq { get; set; }

    public decimal MontoAnticipoSueldo { get; set; }

    public decimal MontoConceptosSueldo { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public decimal TipoCambioConvenido { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdAreaPadre { get; set; }

    public int? NoLiquidacionPadre { get; set; }

    public int? Fase { get; set; }

    public bool? RendimientoValidado { get; set; }
}
