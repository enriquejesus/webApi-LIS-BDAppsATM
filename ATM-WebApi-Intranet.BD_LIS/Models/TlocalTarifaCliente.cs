using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTarifaCliente
{
    public int IdTarifa { get; set; }

    public int IdCliente { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TlocalTipoTarifa IdTarifaNavigation { get; set; } = null!;
}
