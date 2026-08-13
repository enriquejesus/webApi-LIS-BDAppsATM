using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpNcargopendiente
{
    public int IdRecepfactdet { get; set; }

    public int Renglon { get; set; }

    public int? IdProveedor { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Monto { get; set; }

    public virtual CxpProveedor? IdProveedorNavigation { get; set; }

    public virtual CxpRecepfactDet IdRecepfactdetNavigation { get; set; } = null!;
}
