using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContBasesCentcostoGroup
{
    public int IdGroupcto { get; set; }

    public string DescripcionGrupo { get; set; } = null!;

    public virtual ICollection<ContBasesCentrosCosto> ContBasesCentrosCostos { get; set; } = new List<ContBasesCentrosCosto>();
}
