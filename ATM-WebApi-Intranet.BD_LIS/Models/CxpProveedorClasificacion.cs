using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpProveedorClasificacion
{
    public int IdProveedor { get; set; }

    public string NumProveedor { get; set; } = null!;

    public int IdClasificacion { get; set; }
}
