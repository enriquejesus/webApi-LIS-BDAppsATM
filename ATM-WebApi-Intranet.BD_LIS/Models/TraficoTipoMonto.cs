using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTipoMonto
{
    public int TipoMonto { get; set; }

    public string? DescTipoMonto { get; set; }

    public bool? Editable { get; set; }

    public bool? Visible { get; set; }
}
