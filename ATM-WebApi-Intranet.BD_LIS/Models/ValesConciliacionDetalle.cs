using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ValesConciliacionDetalle
{
    public int IdArea { get; set; }

    public int IdConciliacion { get; set; }

    public int IdCombustible { get; set; }

    public int IdTicket { get; set; }

    public virtual TraficoCombustible IdCombustibleNavigation { get; set; } = null!;

    public virtual ValesConciliacion IdConciliacionNavigation { get; set; } = null!;
}
