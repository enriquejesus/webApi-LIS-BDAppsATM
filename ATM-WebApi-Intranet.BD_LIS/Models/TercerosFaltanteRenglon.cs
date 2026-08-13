using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosFaltanteRenglon
{
    public int IdFaltante { get; set; }

    public int Consecutivo { get; set; }

    public int IdTipofaltante { get; set; }

    public decimal MontoFaltante { get; set; }

    public decimal MontoSaldo { get; set; }

    public virtual TercerosFaltante IdFaltanteNavigation { get; set; } = null!;

    public virtual TercerosTipofaltante IdTipofaltanteNavigation { get; set; } = null!;

    public virtual ICollection<TercerosCargoCpago> TercerosCargoCpagos { get; set; } = new List<TercerosCargoCpago>();
}
