using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpressDetalle
{
    public int IdMttoExpressDetalle { get; set; }

    public int IdMttoExpress { get; set; }

    public string IdComponente { get; set; } = null!;

    public virtual MttoComponente IdComponenteNavigation { get; set; } = null!;

    public virtual MttoExpress IdMttoExpressNavigation { get; set; } = null!;

    public virtual ICollection<MttoExpressDetalleInsumo> MttoExpressDetalleInsumos { get; set; } = new List<MttoExpressDetalleInsumo>();
}
