using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoObsBaja
{
    public int IdPersonal { get; set; }

    public int IdArea { get; set; }

    public string? Observaciones { get; set; }

    public DateTime? FechaBaja { get; set; }

    public DateTime? FechaIngreso { get; set; }
}
