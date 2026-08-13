using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoCuentabeneficiarioProveedor
{
    public int IdCuenta { get; set; }

    public int IdProveedor { get; set; }

    public string NumCuenta { get; set; } = null!;

    public int? Consecutivo { get; set; }

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;
}
