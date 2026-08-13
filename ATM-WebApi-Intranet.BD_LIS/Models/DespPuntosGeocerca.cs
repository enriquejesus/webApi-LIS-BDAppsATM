using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPuntosGeocerca
{
    public int? IdGeocerca { get; set; }

    public decimal? Latitud { get; set; }

    public decimal? Longitud { get; set; }
}
