using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFacturaFactoriep
{
    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public decimal FactorIeps { get; set; }

    public virtual TraficoGuium TraficoGuium { get; set; } = null!;
}
