using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvliqren
{
    public int IdConvliq { get; set; }

    public int IdConcepto { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? IvaConcepto { get; set; }

    public decimal? MontoConcepto { get; set; }

    public string? TotalConcepto { get; set; }

    public int? TipoCargado { get; set; }

    public int? TipoVacio { get; set; }

    public int? TipoTractor { get; set; }

    public virtual TraficoConvliq IdConvliqNavigation { get; set; } = null!;
}
