using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTipoViajeSfera
{
    public int IdTipoViajeSfera { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public int? IdRuta { get; set; }
}
