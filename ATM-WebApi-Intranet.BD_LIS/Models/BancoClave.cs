using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class BancoClave
{
    public int IdClave { get; set; }

    public int? TipoOperacion { get; set; }

    public string? CodigoTransaccion { get; set; }

    public string? Descripcion { get; set; }

    public int? IdBanco { get; set; }
}
