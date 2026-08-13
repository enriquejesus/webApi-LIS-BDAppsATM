using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExpressUnidadReporte
{
    public int IdMttoExpressUnidadReporte { get; set; }

    public int IdMttoExpressUnidad { get; set; }

    public int IdArea { get; set; }

    public int IdFolio { get; set; }

    public virtual MttoExpressUnidad IdMttoExpressUnidadNavigation { get; set; } = null!;

    public virtual MttoRepoper MttoRepoper { get; set; } = null!;
}
