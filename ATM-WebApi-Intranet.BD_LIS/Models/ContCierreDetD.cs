using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContCierreDetD
{
    public int Consecutivo { get; set; }

    public string IdModulo { get; set; } = null!;

    public int? Activo { get; set; }

    public string DescDoc { get; set; } = null!;

    public int IdCierre { get; set; }

    public int? IdModulo2 { get; set; }

    public int? IdDocumento { get; set; }

    public virtual ContCierreDet ContCierreDet { get; set; } = null!;

    public virtual ContModulosDocumento? ContModulosDocumento { get; set; }
}
