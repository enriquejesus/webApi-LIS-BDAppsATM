using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaTipocobro
{
    public string TipoCobro { get; set; } = null!;

    public string DescTipocobro { get; set; } = null!;

    public int Consecutivo { get; set; }
}
