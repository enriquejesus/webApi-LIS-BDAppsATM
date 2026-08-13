using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonAnticipo
{
    public int IdArea { get; set; }

    public int NoAnticipo { get; set; }

    public int IdConcepto { get; set; }

    public decimal ImporteAnticipo { get; set; }

    public decimal IvaAnticipo { get; set; }

    public decimal? Cantidad { get; set; }

    public int IdConceptoClasif { get; set; }

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual TraficoAnticipo TraficoAnticipo { get; set; } = null!;
}
