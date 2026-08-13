using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCentroCosto
{
    public int IdCentroCosto { get; set; }

    public string? Descripcion { get; set; }

    public int? TipoCentroCosto { get; set; }

    public string? Observaciones { get; set; }

    public int? IdArea { get; set; }

    public virtual ICollection<ContCatalogoCuentum> ContCatalogoCuenta { get; set; } = new List<ContCatalogoCuentum>();

    public virtual ICollection<ContCentroCostoDet> ContCentroCostoDets { get; set; } = new List<ContCentroCostoDet>();
}
