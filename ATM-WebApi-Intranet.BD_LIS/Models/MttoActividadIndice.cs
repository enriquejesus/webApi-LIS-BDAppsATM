using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoActividadIndice
{
    public string IdActividad { get; set; } = null!;

    public int Consecutivo { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Ruta { get; set; } = null!;

    public virtual MttoActividad IdActividadNavigation { get; set; } = null!;
}
