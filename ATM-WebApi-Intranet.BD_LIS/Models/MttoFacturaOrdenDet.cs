using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoFacturaOrdenDet
{
    public int? IdArea { get; set; }

    public int IdFactOrdenDet { get; set; }

    public int? IdOrden { get; set; }

    public string? Prefijo { get; set; }

    public int? Consecutivo { get; set; }

    public string IdActividad { get; set; } = null!;

    public decimal? Costo { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Cantidad { get; set; }

    public virtual MttoFacturaOrden? MttoFacturaOrden { get; set; }
}
