using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTipoIncidencium
{
    public int Clave { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual ICollection<DespPedidoIncidenciadet> DespPedidoIncidenciadets { get; set; } = new List<DespPedidoIncidenciadet>();
}
