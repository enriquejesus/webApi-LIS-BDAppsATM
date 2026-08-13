using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosCargoPerm
{
    public int IdCargo { get; set; }

    public string DescCargo { get; set; } = null!;

    public int? IvaCargo { get; set; }

    public int RetCargo { get; set; }

    public int? IdIva { get; set; }

    public int IdCxp { get; set; }

    public virtual ICollection<TercerosCargoCpago> TercerosCargoCpagos { get; set; } = new List<TercerosCargoCpago>();

    public virtual ICollection<TercerosTipofaltante> TercerosTipofaltantes { get; set; } = new List<TercerosTipofaltante>();
}
