using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContEjercicioCentrocostoDet
{
    public int IdContEjercicioCentrocostoDet { get; set; }

    public int IdContEjercicioCentrocosto { get; set; }

    public int IdCentrocosto { get; set; }

    public int ConsecutivoCc { get; set; }

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual ContEjercicio IdContEjercicioCentrocostoNavigation { get; set; } = null!;
}
