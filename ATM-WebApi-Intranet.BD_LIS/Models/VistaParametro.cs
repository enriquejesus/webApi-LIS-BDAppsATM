using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VistaParametro
{
    public int? IdVista { get; set; }

    public string? NombreParametro { get; set; }

    public string? TipoDato { get; set; }

    public int? Orden { get; set; }
}
