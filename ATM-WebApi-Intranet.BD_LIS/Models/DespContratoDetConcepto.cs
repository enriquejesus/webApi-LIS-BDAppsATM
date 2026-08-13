using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContratoDetConcepto
{
    public int IdContratodetconcepto { get; set; }

    public int IdOtro { get; set; }

    public int IdContratodet { get; set; }

    public virtual DespContratoDet IdContratodetNavigation { get; set; } = null!;
}
