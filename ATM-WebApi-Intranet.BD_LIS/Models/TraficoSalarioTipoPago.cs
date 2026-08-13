using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoSalarioTipoPago
{
    public int IdTipoPago { get; set; }

    public string? TipoPagoRuta { get; set; }

    public string? DescTipoPago { get; set; }
}
