using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasSubgrupoprov
{
    public int IdTipoprov { get; set; }

    public int IdGrupoprov { get; set; }

    public int IdSubgrupoprov { get; set; }

    public string Descripcion { get; set; } = null!;

    public string? DescCorta { get; set; }

    public virtual ComprasGrupoprov ComprasGrupoprov { get; set; } = null!;
}
