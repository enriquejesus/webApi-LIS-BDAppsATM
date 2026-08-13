using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTarifaforaneodestino
{
    public int IdTarifaforaneodestino { get; set; }

    public int IdTarifaforaneo { get; set; }

    public int IdAreaDestinoforaneo { get; set; }

    public virtual GeneralArea IdAreaDestinoforaneoNavigation { get; set; } = null!;

    public virtual ConsTarifaforaneo IdTarifaforaneoNavigation { get; set; } = null!;
}
