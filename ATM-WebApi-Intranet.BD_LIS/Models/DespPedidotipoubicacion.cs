using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidotipoubicacion
{
    public int IdTipoUbicacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();
}
