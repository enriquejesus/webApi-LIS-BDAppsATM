using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoSerEntreSer
{
    public string IdServicioMaestro { get; set; } = null!;

    public string IdServicioIncluido { get; set; } = null!;

    public virtual MttoServicio IdServicioMaestroNavigation { get; set; } = null!;
}
