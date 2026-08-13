using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConceptoIetu
{
    public int IdConceptoIetu { get; set; }

    public int IdConcepto { get; set; }

    public decimal? PorcAplicacion { get; set; }

    public string? Habilita { get; set; }

    public string? Status { get; set; }

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;
}
