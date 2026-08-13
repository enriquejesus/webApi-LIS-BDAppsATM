using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonLiquidacionPreliq
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public int Consecutivo { get; set; }

    public int NoViaje { get; set; }

    public int IdAreaviaje { get; set; }

    public string? DescConcepto { get; set; }

    public decimal Cantidad { get; set; }

    public decimal MontoConcepto { get; set; }

    public decimal IvaConcepto { get; set; }

    public int IdConcepto { get; set; }

    public int ImpConcepto { get; set; }

    public int HabilitaConcepto { get; set; }

    public string? NoRemision { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public int? NoRefAdeudo { get; set; }

    public int? TipoDoc { get; set; }

    public int? NoAreaDoc { get; set; }

    public int? TipoConcepto { get; set; }

    public int? NaturalezaConcepto { get; set; }

    public decimal? MontoMaxoculta { get; set; }

    public int? IdIva { get; set; }

    public int? IdGasto { get; set; }

    public int? ConsecutivoGasto { get; set; }

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public string? NumFactura { get; set; }

    public DateTime? FechaFactura { get; set; }

    public int? ConceptoFact { get; set; }

    public int? IdProveedor { get; set; }

    public string? FacturaIave { get; set; }

    public int IdAreaAnticipo { get; set; }

    public int NoAnticipo { get; set; }

    public int? IdIncapacidad { get; set; }

    public string? NumDoc { get; set; }

    public DateTime? FechaDoc { get; set; }

    public decimal? MontoSaldo { get; set; }

    public string? Observaciones { get; set; }

    public decimal? MontoRefAnt { get; set; }

    public string? NumAsignacion { get; set; }

    public int IdRetencion { get; set; }

    public decimal? PorcRetencion { get; set; }

    public decimal? MontoRetencion { get; set; }

    public int? ConceptoCriterio { get; set; }

    public int? ConceptoCriterioMonto { get; set; }

    public int TipoSueldogasto { get; set; }

    public decimal? MontoTipoCambio { get; set; }

    public decimal TipoCambioConvenido { get; set; }

    public int IdTipoMoneda { get; set; }
}
