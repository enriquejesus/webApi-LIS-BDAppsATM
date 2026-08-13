using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoClienteAddendaPago
{
    public int Consecutivo { get; set; }

    public int IdCliente { get; set; }

    public string? Descripcion { get; set; }

    public string? Valor { get; set; }

    public string? Campo { get; set; }

    public int Requerido { get; set; }
}
