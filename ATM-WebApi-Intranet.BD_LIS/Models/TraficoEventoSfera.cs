using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoEventoSfera
{
    public int IdEventoSfera { get; set; }

    public int? Codigo { get; set; }

    public string? Descripcion { get; set; }

    public decimal? Monto { get; set; }

    public string? Tipo { get; set; }

    public string? Observaciones { get; set; }
}
