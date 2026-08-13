using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonPoliza
{
    public int IdPoliza { get; set; }

    public int NumMvto { get; set; }

    public decimal Importe { get; set; }

    public string RefeMvto { get; set; } = null!;

    public string DescMvto { get; set; } = null!;

    public string IdCr1 { get; set; } = null!;

    public string TipoMvto { get; set; } = null!;

    public string? IdCr2 { get; set; }

    public string? IdCr3 { get; set; }

    public string? IdCr4 { get; set; }
}
