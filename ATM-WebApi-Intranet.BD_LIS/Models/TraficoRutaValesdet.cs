using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaValesdet
{
    public int Consecutivo { get; set; }

    public int? IdRuta { get; set; }

    public int IdVale { get; set; }

    public decimal? CantidadComb { get; set; }

    public string? TipoComb { get; set; }

    public int? IdProveedor { get; set; }

    public int? TipoCarga { get; set; }

    public decimal? Precio { get; set; }

    public int? IdIva { get; set; }

    public decimal? FactorIva { get; set; }

    public string? Observaciones { get; set; }

    public virtual TraficoRutaVale ConsecutivoNavigation { get; set; } = null!;
}
