using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ClienteTolerancium
{
    public int IdTolerancia { get; set; }

    public int IdCliente { get; set; }

    public decimal Tolerancia { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;
}
