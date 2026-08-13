using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RoutechPedidoProducto
{
    public int IdRoutechOp { get; set; }

    public int IdPedidopk { get; set; }

    public int IdProducto { get; set; }

    public decimal? Cantidad { get; set; }
}
