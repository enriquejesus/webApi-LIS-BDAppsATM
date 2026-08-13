using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class Concepto
{
    public int NoLiquidacion { get; set; }

    public DateTime FechaLiquidacion { get; set; }

    public int NoViaje { get; set; }

    public int Consecutivo { get; set; }

    public int IdConcepto { get; set; }

    public string? DescConcepto { get; set; }

    public decimal Cantidad { get; set; }

    public decimal? MontoConcepto { get; set; }

    public decimal IvaConcepto { get; set; }

    public int IdPersonal { get; set; }

    public int IdArea { get; set; }

    public string StatusLiq { get; set; } = null!;
}
