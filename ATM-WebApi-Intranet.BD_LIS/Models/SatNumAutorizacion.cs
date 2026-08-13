using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatNumAutorizacion
{
    public int IdAutorizacion { get; set; }

    public int IdArea { get; set; }

    public int IdDoc { get; set; }

    public int IdTipoDoc { get; set; }

    public string NumAutorizacionPac { get; set; } = null!;
}
