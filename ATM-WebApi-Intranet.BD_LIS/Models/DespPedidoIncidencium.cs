using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoIncidencium
{
    public int IdIncidencia { get; set; }

    public DateTime FechaIncidencia { get; set; }

    public int IdPersonal { get; set; }

    public string NumPedido { get; set; } = null!;

    public int NoViaje { get; set; }

    public int IdAsignacion { get; set; }

    public int IdArea { get; set; }

    public virtual ICollection<DespPedidoIncidenciadet> DespPedidoIncidenciadets { get; set; } = new List<DespPedidoIncidenciadet>();

    public virtual PersonalPersonal IdPersonalNavigation { get; set; } = null!;
}
