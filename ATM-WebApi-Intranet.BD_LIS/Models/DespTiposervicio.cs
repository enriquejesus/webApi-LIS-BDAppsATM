using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespTiposervicio
{
    public string TipoServ { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int Consecutivo { get; set; }

    public string Status { get; set; } = null!;

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();
}
