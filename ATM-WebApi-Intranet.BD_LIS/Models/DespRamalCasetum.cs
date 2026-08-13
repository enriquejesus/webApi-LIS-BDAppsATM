using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRamalCasetum
{
    public int IdRamal { get; set; }

    public int IdCaseta { get; set; }

    public string CasetaEntrega { get; set; } = null!;

    public virtual TraficoCasetum IdCasetaNavigation { get; set; } = null!;

    public virtual DespRamal IdRamalNavigation { get; set; } = null!;
}
