using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContTipoPoliza
{
    public int IdTipoPoliza { get; set; }

    public string? DescCorta { get; set; }

    public string? Descripcion { get; set; }

    public string? Status { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public int IdRazon { get; set; }

    public int? IdTipocont { get; set; }

    public virtual ICollection<ContPolizaSeries> ContPolizaSeries { get; set; } = new List<ContPolizaSeries>();

    public virtual ComprasRazonSocial IdRazonNavigation { get; set; } = null!;

    public virtual ContTipoContabilidad? IdTipocontNavigation { get; set; }
}
