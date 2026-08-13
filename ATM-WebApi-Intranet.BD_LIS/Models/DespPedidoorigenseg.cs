using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoorigenseg
{
    public int IdOrigen { get; set; }

    public string DescOrigen { get; set; } = null!;

    public virtual ICollection<DespPedidoseguimiento> DespPedidoseguimientos { get; set; } = new List<DespPedidoseguimiento>();
}
