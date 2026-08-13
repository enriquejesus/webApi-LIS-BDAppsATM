using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidostatus
{
    public int StatusPedido { get; set; }

    public string DescStatuspedido { get; set; } = null!;

    public int Duracion { get; set; }

    public string DuracionLibre { get; set; } = null!;

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();
}
