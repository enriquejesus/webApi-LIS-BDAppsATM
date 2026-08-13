using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SacVideosCliente
{
    public int IdVideoCliente { get; set; }

    public int IdVideo { get; set; }

    public int IdCliente { get; set; }

    public int Orden { get; set; }

    public int SiguienteAccion { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual SacVideo IdVideoNavigation { get; set; } = null!;
}
