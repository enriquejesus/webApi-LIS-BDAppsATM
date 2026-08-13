using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAsignaciondet
{
    public int IdAsignacion { get; set; }

    public int Consecutivo { get; set; }

    public int IdAreaPedido { get; set; }

    public int IdPedido { get; set; }

    public int IdPedidopk { get; set; }

    public virtual DespAsignacion IdAsignacionNavigation { get; set; } = null!;

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;
}
