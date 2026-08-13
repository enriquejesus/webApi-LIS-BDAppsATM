using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizaCaja
{
    public int IdPoliza { get; set; }

    public int IdCaja { get; set; }

    public virtual CCaja IdCajaNavigation { get; set; } = null!;

    public virtual ContPoliza IdPolizaNavigation { get; set; } = null!;
}
