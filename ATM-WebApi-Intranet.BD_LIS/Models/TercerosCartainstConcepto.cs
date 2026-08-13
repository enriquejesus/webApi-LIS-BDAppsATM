using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCartainstConcepto
{
    public int IdArea { get; set; }

    public int IdCarta { get; set; }

    public string Concepto { get; set; } = null!;

    public decimal Tarifa { get; set; }

    public virtual TercerosCartaInstruccione IdCartaNavigation { get; set; } = null!;
}
