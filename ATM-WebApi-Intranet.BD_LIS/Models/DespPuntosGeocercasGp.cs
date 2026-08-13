using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPuntosGeocercasGp
{
    public int? IdGeocercaGps { get; set; }

    public string? SistemaOrigen { get; set; }

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }
}
