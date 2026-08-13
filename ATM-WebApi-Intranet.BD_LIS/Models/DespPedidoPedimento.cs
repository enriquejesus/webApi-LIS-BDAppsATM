using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoPedimento
{
    public int IdPedidoPedimento { get; set; }

    public int IdArea { get; set; }

    public int IdPedido { get; set; }

    public int Consecutivo { get; set; }

    public string NumPedimento { get; set; } = null!;

    public virtual DespPedidoProducto DespPedidoProducto { get; set; } = null!;
}
