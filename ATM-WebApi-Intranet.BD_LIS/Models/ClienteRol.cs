using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ClienteRol
{
    public int IdClienterol { get; set; }

    public int IdCliente { get; set; }

    public int IdTiporol { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;

    public virtual ClienteTipoderol IdTiporolNavigation { get; set; } = null!;
}
