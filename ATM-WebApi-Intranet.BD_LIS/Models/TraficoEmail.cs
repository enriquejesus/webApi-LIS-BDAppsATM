using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoEmail
{
    public int IdGrupo { get; set; }

    public int IdCliente { get; set; }

    public string Descripcion { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<TraficoEmaildet> TraficoEmaildets { get; set; } = new List<TraficoEmaildet>();
}
