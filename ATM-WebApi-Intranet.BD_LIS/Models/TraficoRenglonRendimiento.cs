using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonRendimiento
{
    public int IdRendimiento { get; set; }

    public int IdRuta { get; set; }

    public int IdProducto { get; set; }

    public int IdFraccion { get; set; }

    public virtual TraficoRendimiento IdRendimientoNavigation { get; set; } = null!;
}
