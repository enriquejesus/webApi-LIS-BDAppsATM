using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoActividadCategorium
{
    public string IdActividad { get; set; } = null!;

    public int IdCategoria { get; set; }

    public int Cantidad { get; set; }

    public decimal? Duracion { get; set; }

    public virtual MttoActividad IdActividadNavigation { get; set; } = null!;
}
