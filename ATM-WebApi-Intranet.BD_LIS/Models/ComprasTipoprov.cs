using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasTipoprov
{
    public int IdTipoprov { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }

    public virtual ICollection<ComprasGrupoprov> ComprasGrupoprovs { get; set; } = new List<ComprasGrupoprov>();
}
