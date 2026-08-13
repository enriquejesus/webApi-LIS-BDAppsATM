using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonGuiaMultiubicacione
{
    public int? IdArea { get; set; }

    public int? NoGuia { get; set; }

    public int? IdProducto { get; set; }

    public int? Consecutivo { get; set; }

    public int? Cantidad { get; set; }

    public int? IdUbicacion { get; set; }
}
