using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoLiquidacionCheque
{
    public int NoLiquidacion { get; set; }

    public string StatusLiq { get; set; } = null!;

    public DateTime FechaLiquidacion { get; set; }

    public string? NoPoliza { get; set; }

    public decimal MontoGastos { get; set; }

    public decimal MontoGastosIva { get; set; }

    public decimal MontoDAnticipo { get; set; }
}
