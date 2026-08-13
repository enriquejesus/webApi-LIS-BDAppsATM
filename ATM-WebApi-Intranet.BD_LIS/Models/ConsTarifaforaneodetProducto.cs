using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaforaneodetProducto
{
    public int IdTarifafordetprod { get; set; }

    public int IdTarifafordet { get; set; }

    public int IdProducto { get; set; }

    public decimal TarifaProducto { get; set; }

    public virtual ConsProducto IdProductoNavigation { get; set; } = null!;

    public virtual ConsTarifaforaneodet IdTarifafordetNavigation { get; set; } = null!;
}
