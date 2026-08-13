using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAntena
{
    public int Consecutivo { get; set; }

    public int IdLocalizador { get; set; }

    public string Mctnumber { get; set; } = null!;

    public string IdUnidad { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }
}
