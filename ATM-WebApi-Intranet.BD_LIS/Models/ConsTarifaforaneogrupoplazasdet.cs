using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaforaneogrupoplazasdet
{
    public int IdGrupoplazadet { get; set; }

    public int IdGrupoplazas { get; set; }

    public int IdPlaza { get; set; }

    public virtual ConsTarifaforaneogrupoplaza IdGrupoplazasNavigation { get; set; } = null!;

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;
}
