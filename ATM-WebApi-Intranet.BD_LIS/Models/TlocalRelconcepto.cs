using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalRelconcepto
{
    public int IdRelacion { get; set; }

    public int IdConcepto { get; set; }

    public int IdProveedor { get; set; }

    public int IdTipoperacion { get; set; }

    public decimal FactorDeducible { get; set; }

    public int? IdConceptoRetencion { get; set; }

    public decimal? FactorRetencion { get; set; }
}
