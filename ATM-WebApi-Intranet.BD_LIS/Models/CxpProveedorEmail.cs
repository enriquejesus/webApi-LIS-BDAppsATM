using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpProveedorEmail
{
    public int IdEmail { get; set; }

    public string Email { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public int IdProveedor { get; set; }

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;
}
