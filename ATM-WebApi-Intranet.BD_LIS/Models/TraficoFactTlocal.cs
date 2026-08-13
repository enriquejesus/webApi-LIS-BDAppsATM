using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoFactTlocal
{
    public int IdFactSolictud { get; set; }

    public int NoGuia { get; set; }

    public int IdAreaguia { get; set; }

    public int IdSolicitud { get; set; }

    public int IdAreasol { get; set; }

    public string NumSolicitud { get; set; } = null!;

    public decimal? MontoTarifa { get; set; }
}
