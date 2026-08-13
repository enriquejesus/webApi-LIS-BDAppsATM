using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpressUnidadDetalle
{
    public int IdMttoExpressUnidadDetalle { get; set; }

    public int IdMttoExpressUnidad { get; set; }

    public string IdComponente { get; set; } = null!;

    public int IdAccion { get; set; }

    public virtual MttoAccione IdAccionNavigation { get; set; } = null!;

    public virtual MttoComponente IdComponenteNavigation { get; set; } = null!;

    public virtual MttoExpressUnidad IdMttoExpressUnidadNavigation { get; set; } = null!;

    public virtual ICollection<MttoExpressUnidadDetalleInsumo> MttoExpressUnidadDetalleInsumos { get; set; } = new List<MttoExpressUnidadDetalleInsumo>();
}
