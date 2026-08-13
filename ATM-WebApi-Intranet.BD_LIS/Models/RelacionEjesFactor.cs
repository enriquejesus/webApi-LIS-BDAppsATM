using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RelacionEjesFactor
{
    public string? TipoUnidad { get; set; }

    public int? NoEjes { get; set; }

    public decimal? Factor { get; set; }
}
