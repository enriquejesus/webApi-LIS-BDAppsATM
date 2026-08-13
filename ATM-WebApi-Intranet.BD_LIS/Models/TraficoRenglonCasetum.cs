using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonCasetum
{
    public int IdCaseta { get; set; }

    public int NoDeEjes { get; set; }

    public decimal Tarifas { get; set; }

    public decimal MontoIave { get; set; }

    public int IdCarril { get; set; }

    public virtual TraficoCasetum IdCasetaNavigation { get; set; } = null!;
}
