using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipomovimiento
{
    public int IdTipomov { get; set; }

    public string? Descripcion { get; set; }

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglons { get; set; } = new List<DespPedidoRenglon>();
}
