using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoInsumosActividad
{
    public string IdActividad { get; set; } = null!;

    public string IdInsumo { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string? IdUnidad { get; set; }

    public virtual MttoActividad IdActividadNavigation { get; set; } = null!;
}
