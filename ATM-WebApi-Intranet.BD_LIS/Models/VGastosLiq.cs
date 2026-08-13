using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VGastosLiq
{
    public int IdArea { get; set; }

    public int NoLiquidacion { get; set; }

    public DateTime FechaLiquidacion { get; set; }

    public decimal MontoDAnticipo { get; set; }

    public decimal MontoGastosLiq { get; set; }

    public decimal MontoGastosComp { get; set; }

    public int IdPersonal { get; set; }

    public int CantViajes { get; set; }

    public string? ComentariosLiq { get; set; }

    public string? ComentariosComp { get; set; }

    public string StatusLiq { get; set; } = null!;

    public string StatusComp { get; set; } = null!;

    public decimal MontoGastosIva { get; set; }

    public int Consecutivo { get; set; }

    public int NoViaje { get; set; }

    public int IdAreaviaje { get; set; }

    public string? DescConcepto { get; set; }

    public decimal Cantidad { get; set; }

    public decimal? MontoConcepto { get; set; }

    public decimal? IvaConcepto { get; set; }

    public int IdConcepto { get; set; }

    public int? ImpConcepto { get; set; }

    public int HabilitaConcepto { get; set; }

    public int? TipoConcepto { get; set; }

    public int? NaturalezaConcepto { get; set; }
}
