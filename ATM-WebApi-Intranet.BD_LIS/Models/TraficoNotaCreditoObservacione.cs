using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoNotaCreditoObservacione
{
    public int IdNcredito { get; set; }

    public int Consecutivo { get; set; }

    public string Campo1 { get; set; } = null!;

    public string Campo2 { get; set; } = null!;

    public string Campo3 { get; set; } = null!;

    public string Campo4 { get; set; } = null!;

    public virtual TraficoNotaCredito IdNcreditoNavigation { get; set; } = null!;
}
