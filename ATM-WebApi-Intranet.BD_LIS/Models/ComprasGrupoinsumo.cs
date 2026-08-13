using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasGrupoinsumo
{
    public int IdTipoinsumo { get; set; }

    public int IdGrupoinsumo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }

    public virtual ICollection<ComprasSubgrupoinsumo> ComprasSubgrupoinsumos { get; set; } = new List<ComprasSubgrupoinsumo>();
}
