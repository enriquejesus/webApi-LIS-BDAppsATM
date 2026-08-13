using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoNotaObservacionesGeneral
{
    public int IdNcreditog { get; set; }

    public int Consecutivo { get; set; }

    public string? Campo1 { get; set; }

    public string? Campo2 { get; set; }

    public string? Campo3 { get; set; }

    public string? Campo4 { get; set; }

    public virtual TraficoNotaCreditog IdNcreditogNavigation { get; set; } = null!;
}
