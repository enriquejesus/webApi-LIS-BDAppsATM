using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonNcargo
{
    public int IdNcargo { get; set; }

    public int Consecutivo { get; set; }

    public string DescRencargo { get; set; } = null!;

    public int IdOtro { get; set; }

    public decimal FactorIva { get; set; }

    public decimal Monto { get; set; }

    public decimal MontoIva { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal PorcRetencion { get; set; }

    public int IdIva { get; set; }

    public int IdRetencion { get; set; }

    public decimal? SubtotalPreciso { get; set; }

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public virtual TraficoNotaCargo IdNcargoNavigation { get; set; } = null!;

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;
}
