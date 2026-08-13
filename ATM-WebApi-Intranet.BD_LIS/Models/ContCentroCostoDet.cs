using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCentroCostoDet
{
    public int IdCentroCosto { get; set; }

    public int Renglon { get; set; }

    public string? IdUnidad { get; set; }

    public virtual ContCentroCosto IdCentroCostoNavigation { get; set; } = null!;

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }
}
