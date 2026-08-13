using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoseguimiento
{
    public int IdSegpedido { get; set; }

    public int IdStatusseg { get; set; }

    public int IdPedidopk { get; set; }

    public DateTime FechaStatusseg { get; set; }

    public string Posicion { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string NotasSeguimiento { get; set; } = null!;

    public int IdOrigen { get; set; }

    public int IdArea { get; set; }

    public int IdAreaDestino { get; set; }

    public int IdAsignacion { get; set; }

    public virtual DespPedidoorigenseg IdOrigenNavigation { get; set; } = null!;

    public virtual DespPedidostatusseguimiento IdStatussegNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdUsuarioNavigation { get; set; } = null!;
}
