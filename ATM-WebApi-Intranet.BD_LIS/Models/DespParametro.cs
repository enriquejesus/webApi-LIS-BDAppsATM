using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespParametro
{
    public int IdArea { get; set; }

    public int NumAsignacionMax { get; set; }

    public string NumAsignacionAlpha { get; set; } = null!;

    public string NumAsignacionFormat { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;
}
