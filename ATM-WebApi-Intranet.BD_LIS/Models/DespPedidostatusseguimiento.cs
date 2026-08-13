using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidostatusseguimiento
{
    public int IdStatusseg { get; set; }

    public string StatusSeguimiento { get; set; } = null!;

    public string DescStatusseg { get; set; } = null!;

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedidoseguimiento> DespPedidoseguimientos { get; set; } = new List<DespPedidoseguimiento>();
}
