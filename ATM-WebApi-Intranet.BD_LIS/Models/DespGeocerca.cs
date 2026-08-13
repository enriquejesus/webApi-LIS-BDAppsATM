using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespGeocerca
{
    public int IdGeocerca { get; set; }

    public string? Nombre { get; set; }

    public int? IdGeoGps { get; set; }

    public string? ProvGps { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? IdModifico { get; set; }

    public int EnviaAlarma { get; set; }
}
