using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoHistogramaDetalle
{
    public int IdHistogramaDetalle { get; set; }

    public int IdHistograma { get; set; }

    public string IdServicio { get; set; } = null!;

    public virtual MttoHistogramaServiciosUnidad IdHistogramaNavigation { get; set; } = null!;

    public virtual MttoServicio IdServicioNavigation { get; set; } = null!;
}
