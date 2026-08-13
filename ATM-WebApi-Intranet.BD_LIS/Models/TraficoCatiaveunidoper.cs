using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCatiaveunidoper
{
    public int IdIaveunidadoper { get; set; }

    public string? IdUnidad { get; set; }

    public DateTime? FechaIniMov { get; set; }

    public DateTime? FechaFinMov { get; set; }

    public string? TipoUnidad { get; set; }

    public int? IdArea { get; set; }

    public string? NoTarjetaIave { get; set; }

    public int? UltimoMov { get; set; }

    public int? IdAreaConc { get; set; }

    public int? IdConfig { get; set; }

    public int Multi { get; set; }

    public virtual GeneralRevconfigarchivo? IdConfigNavigation { get; set; }
}
