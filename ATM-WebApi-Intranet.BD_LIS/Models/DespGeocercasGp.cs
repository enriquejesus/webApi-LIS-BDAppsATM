using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespGeocercasGp
{
    public int IdGeocercaGps { get; set; }

    public string SistemaOrigen { get; set; } = null!;

    public string? NombreGps { get; set; }
}
