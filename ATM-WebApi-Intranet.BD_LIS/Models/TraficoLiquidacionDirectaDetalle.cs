using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionDirectaDetalle
{
    public int IdLiqdirdet { get; set; }

    public int IdLiqdir { get; set; }

    public int? IdPercepcion { get; set; }

    public int? IdDeduccion { get; set; }

    public int Cantidad { get; set; }

    public decimal? Gravable { get; set; }

    public decimal? Excento { get; set; }

    public int? IdOtrosPagos { get; set; }

    public virtual TraficoLiquidacionDirectum IdLiqdirNavigation { get; set; } = null!;
}
