using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpProveedorDepto
{
    public int IdUnico { get; set; }

    public int IdProveedor { get; set; }

    public int IdAreaDepto { get; set; }

    public int IdDepto { get; set; }

    public virtual GeneralDepartamento GeneralDepartamento { get; set; } = null!;

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;
}
