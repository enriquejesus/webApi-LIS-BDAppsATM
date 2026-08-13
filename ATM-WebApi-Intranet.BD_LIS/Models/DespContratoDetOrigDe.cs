using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespContratoDetOrigDe
{
    public int IdContratodetod { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public int IdContratodet { get; set; }

    public virtual DespContratoDet IdContratodetNavigation { get; set; } = null!;
}
