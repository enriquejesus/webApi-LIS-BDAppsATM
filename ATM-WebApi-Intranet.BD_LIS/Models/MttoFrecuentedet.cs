using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoFrecuentedet
{
    public int IdFolio { get; set; }

    public int IdArea { get; set; }

    public string IdActividad { get; set; } = null!;

    public int NoVeces { get; set; }

    public int IdAccion { get; set; }

    public string IdComponente { get; set; } = null!;

    public virtual MttoAccione IdAccionNavigation { get; set; } = null!;

    public virtual MttoFrecuente MttoFrecuente { get; set; } = null!;
}
