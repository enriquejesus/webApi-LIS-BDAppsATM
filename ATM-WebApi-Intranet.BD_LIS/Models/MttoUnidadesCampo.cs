using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoUnidadesCampo
{
    public string IdUnidad { get; set; } = null!;

    public decimal Paso { get; set; }

    public int Fac { get; set; }

    public string? Esn { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
