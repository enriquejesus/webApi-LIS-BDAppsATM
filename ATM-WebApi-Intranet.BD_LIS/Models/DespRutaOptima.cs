using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRutaOptima
{
    public int Id { get; set; }

    public int IdRuta { get; set; }

    public int IdCliente { get; set; }

    public int IdArea { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
