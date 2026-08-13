using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRemthermo
{
    public int IdRemthermo { get; set; }

    public int IdTipothermo { get; set; }

    public string IdLinea { get; set; } = null!;

    public string IdRemolque { get; set; } = null!;

    public virtual DespTipothermo IdTipothermoNavigation { get; set; } = null!;
}
