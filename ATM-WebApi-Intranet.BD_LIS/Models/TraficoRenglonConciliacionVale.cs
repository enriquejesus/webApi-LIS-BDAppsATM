using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonConciliacionVale
{
    public int IdRenglonConciliacion { get; set; }

    public int? IdConciliacion { get; set; }

    public int? NoLiquidacion { get; set; }

    public virtual TraficoConciliacionVale? IdConciliacionNavigation { get; set; }
}
