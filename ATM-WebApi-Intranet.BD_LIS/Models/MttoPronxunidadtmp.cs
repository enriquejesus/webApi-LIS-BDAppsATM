using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoPronxunidadtmp
{
    public string IdUnidad { get; set; } = null!;

    public int? IdArea { get; set; }

    public int? IdOrden { get; set; }

    public string? EstadoOrden { get; set; }
}
