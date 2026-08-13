using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoExcepcione
{
    public int IdOrden { get; set; }

    public int? IdArea { get; set; }

    public string? IdEquipo { get; set; }

    public int? IdCausa { get; set; }

    public decimal? Presupuesto { get; set; }

    public string? Notas { get; set; }

    public DateTime? SalidaLogistica { get; set; }
}
