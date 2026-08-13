using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpTipoperacion
{
    public int IdTipoperacion { get; set; }

    public string Descripcion { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string? Clave { get; set; }

    public int? IdTipotercero { get; set; }
}
