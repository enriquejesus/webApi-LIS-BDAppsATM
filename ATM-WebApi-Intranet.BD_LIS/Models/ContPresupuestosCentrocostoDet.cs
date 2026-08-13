using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPresupuestosCentrocostoDet
{
    public int IdContPresupuestosCentrocostoDet { get; set; }

    public int IdContPresupuestosCentrocosto { get; set; }

    public int IdCentrocosto { get; set; }

    public int ConsecutivoCc { get; set; }

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual ContPresupuestosCentrocosto IdContPresupuestosCentrocostoNavigation { get; set; } = null!;
}
