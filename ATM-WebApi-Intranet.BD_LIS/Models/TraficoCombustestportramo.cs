using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCombustestportramo
{
    public int IdCombustestportramo { get; set; }

    public int IdCombest { get; set; }

    public int IdTramo { get; set; }

    public int Kmsest { get; set; }

    public virtual TraficoCombustibleest IdCombestNavigation { get; set; } = null!;

    public virtual TraficoTramo IdTramoNavigation { get; set; } = null!;
}
