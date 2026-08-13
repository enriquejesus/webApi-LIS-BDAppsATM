using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasTipoinsumo
{
    public int IdTipoinsumo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }
}
