using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpDesctoprontopago
{
    public int Renglon { get; set; }

    public int IdProveedor { get; set; }

    public int Diasplazo { get; set; }

    public decimal Descto { get; set; }

    public virtual CxpProveedor IdProveedorNavigation { get; set; } = null!;
}
