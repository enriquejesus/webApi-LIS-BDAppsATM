using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpRecepfactDetTipoOrigen
{
    public int TipoOrigen { get; set; }

    public string? DescMov { get; set; }

    public int AplicaEval { get; set; }

    public virtual ICollection<CxpRecepfactDet> CxpRecepfactDets { get; set; } = new List<CxpRecepfactDet>();
}
