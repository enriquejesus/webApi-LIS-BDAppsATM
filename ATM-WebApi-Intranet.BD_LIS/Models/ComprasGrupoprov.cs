using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasGrupoprov
{
    public int IdTipoprov { get; set; }

    public int IdGrupoprov { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }

    public virtual ICollection<ComprasSubgrupoprov> ComprasSubgrupoprovs { get; set; } = new List<ComprasSubgrupoprov>();

    public virtual ComprasTipoprov IdTipoprovNavigation { get; set; } = null!;
}
