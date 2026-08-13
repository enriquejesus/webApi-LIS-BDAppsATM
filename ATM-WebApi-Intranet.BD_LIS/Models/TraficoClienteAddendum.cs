using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteAddendum
{
    public int Consecutivo { get; set; }

    public int IdCliente { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Valor { get; set; } = null!;

    public string Campo { get; set; } = null!;

    public int Requerido { get; set; }
}
