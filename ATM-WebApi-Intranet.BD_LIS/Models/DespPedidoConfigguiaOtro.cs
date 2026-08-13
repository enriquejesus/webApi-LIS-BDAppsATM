using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPedidoConfigguiaOtro
{
    public int IdConfigguia { get; set; }

    public int Consecutivo { get; set; }

    public string DescOtro { get; set; } = null!;

    public decimal Monto { get; set; }

    public decimal IvaOtro { get; set; }

    public int IdOtro { get; set; }

    public virtual DespPedidoConfigguium IdConfigguiaNavigation { get; set; } = null!;
}
