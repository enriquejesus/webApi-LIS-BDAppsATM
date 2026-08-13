using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoViajePunto
{
    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int IdPunto { get; set; }

    public int? IdCliente { get; set; }

    public int? IdPlaza { get; set; }

    public string? Tipo { get; set; }

    public DateTime? FIniProg { get; set; }

    public DateTime? FFinProg { get; set; }

    public DateTime? FIniReal { get; set; }

    public DateTime? FFinReal { get; set; }

    public DateTime? FLlegadaProg { get; set; }

    public DateTime? FLlegadaReal { get; set; }

    public DateTime? FCdiniProg { get; set; }

    public DateTime? FCdiniReal { get; set; }

    public DateTime? FCdfinProg { get; set; }

    public DateTime? FCdfinReal { get; set; }

    public DateTime? FSalidaProg { get; set; }

    public DateTime? FSalidaReal { get; set; }

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
