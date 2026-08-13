using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoOtrofamilium
{
    public int IdOtrofamilia { get; set; }

    public int IdOtro { get; set; }

    public int IdArticulo { get; set; }

    public int IdFamilia { get; set; }

    public int Rubro { get; set; }

    public virtual GeneralFamilia GeneralFamilia { get; set; } = null!;

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;
}
