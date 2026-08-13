using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoActividadServicio
{
    public string IdServicio { get; set; } = null!;

    public string IdActividad { get; set; } = null!;

    public virtual MttoActividad IdActividadNavigation { get; set; } = null!;
}
