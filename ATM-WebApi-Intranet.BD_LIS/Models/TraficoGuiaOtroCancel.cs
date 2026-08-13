using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGuiaOtroCancel
{
    public int IdGuiaotrocancel { get; set; }

    public int IdArea { get; set; }

    public int NoGuia { get; set; }

    public string NumGuia { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal MontoIvaOtro { get; set; }

    public decimal MontoTipoCambio { get; set; }

    public int IdOtro { get; set; }

    public string DescOtro { get; set; } = null!;

    public int IdAreafact { get; set; }

    public int NoGuiafact { get; set; }

    public string NumFactura { get; set; } = null!;
}
