using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonComp
{
    public int IdComp { get; set; }

    public int Consecutivo { get; set; }

    public int NoViaje { get; set; }

    public int IdAreaviaje { get; set; }

    public string? DescConcepto { get; set; }

    public decimal Cantidad { get; set; }

    public decimal MontoConcepto { get; set; }

    public decimal IvaConcepto { get; set; }

    public int IdConcepto { get; set; }

    public int HabilitaConcepto { get; set; }

    public int? ImpConcepto { get; set; }

    public int? TipoConcepto { get; set; }

    public int? NaturalezaConcepto { get; set; }

    public string? NoRemision { get; set; }

    public int? IdTipoAdeudo { get; set; }

    public int? NoRefAdeudo { get; set; }

    public int? TipoDoc { get; set; }

    public int? NoAreaDoc { get; set; }

    public int IdIva { get; set; }

    public int? Factura { get; set; }

    public int? FacturaConsecutivo { get; set; }

    public int IdRetencion { get; set; }

    public decimal? PorcRetencion { get; set; }

    public decimal? MontoRetencion { get; set; }

    public virtual TraficoComp IdCompNavigation { get; set; } = null!;

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual GeneralIva IdIvaNavigation { get; set; } = null!;
}
