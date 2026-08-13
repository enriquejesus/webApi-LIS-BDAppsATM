using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpParametro
{
    public int IdArea { get; set; }

    public int? DiaPago { get; set; }

    public string? PeriodoPago { get; set; }

    public int IdAreapago { get; set; }

    public virtual GeneralArea IdAreapagoNavigation { get; set; } = null!;
}
