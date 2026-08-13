using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConvenioOtro
{
    public int IdConvenio { get; set; }

    public int IdCliente { get; set; }

    public int Consecutivo { get; set; }

    public string ConvDescOtro { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal ConvIvaOtro { get; set; }

    public int IdOtro { get; set; }

    public decimal MontoRetencion { get; set; }

    public decimal? Descuento { get; set; }

    public bool? Agrupado { get; set; }
}
