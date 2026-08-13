using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoDiastransito
{
    public string? IdUnidad { get; set; }

    public DateTime? FechaViaje { get; set; }

    public int? DiaTransito { get; set; }

    public int? NoGuia { get; set; }
}
