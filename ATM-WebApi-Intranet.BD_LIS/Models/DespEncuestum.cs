using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespEncuestum
{
    public int IdArea { get; set; }

    public int IdPedido { get; set; }

    public int IdPregunta { get; set; }

    public int IdCliente { get; set; }

    public DateTime Fecha { get; set; }

    public int Ponderacion { get; set; }

    public int Calificacion { get; set; }

    public int IdPedidopk { get; set; }

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;
}
