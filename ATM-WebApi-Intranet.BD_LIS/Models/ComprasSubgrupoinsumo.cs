using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasSubgrupoinsumo
{
    public int IdTipoinsumo { get; set; }

    public int IdGrupoinsumo { get; set; }

    public int IdSubgrupoinsumo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }

    public virtual ComprasGrupoinsumo ComprasGrupoinsumo { get; set; } = null!;
}
