using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizaAlmacen
{
    public int IdPoliza { get; set; }

    public int IdArea { get; set; }

    public int IdDepto { get; set; }

    public virtual GeneralDepartamento GeneralDepartamento { get; set; } = null!;

    public virtual ContPoliza IdPolizaNavigation { get; set; } = null!;
}
