using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosTipofaltante
{
    public int IdTipofaltante { get; set; }

    public string NumMotivo { get; set; } = null!;

    public string DescMotivo { get; set; } = null!;

    public int? IdCargo { get; set; }

    public string SistOrigen { get; set; } = null!;

    public virtual TercerosCargoPerm? IdCargoNavigation { get; set; }

    public virtual ICollection<TercerosFaltanteRenglon> TercerosFaltanteRenglons { get; set; } = new List<TercerosFaltanteRenglon>();
}
