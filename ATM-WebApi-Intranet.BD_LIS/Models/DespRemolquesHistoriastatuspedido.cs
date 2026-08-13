using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRemolquesHistoriastatuspedido
{
    public int IdHiststatusped { get; set; }

    public int IdConsecutivo { get; set; }

    public int IdAreapedido { get; set; }

    public int IdPedido { get; set; }

    public int IdPedidopk { get; set; }

    public virtual DespRemolquesHistoriastatus IdConsecutivoNavigation { get; set; } = null!;

    public virtual DespPedido IdPedidopkNavigation { get; set; } = null!;
}
