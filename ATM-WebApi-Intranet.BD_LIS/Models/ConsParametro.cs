using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsParametro
{
    public int IdArea { get; set; }

    public int NumSolicitudMax { get; set; }

    public string NumSolicitudAlpha { get; set; } = null!;

    public string NumSolicitudFormat { get; set; } = null!;

    public int NumRepartoMax { get; set; }

    public string NumRepartoAlpha { get; set; } = null!;

    public string NumRepartoFormat { get; set; } = null!;

    public int NumEmbforaneoMax { get; set; }

    public string NumEmbforaneoAlpha { get; set; } = null!;

    public string NumEmbforaneoFormat { get; set; } = null!;

    public string Consecutivo { get; set; } = null!;

    public int DifHorario { get; set; }

    public int? IdRepartoVersionCcp { get; set; }

    public int? IdEmbforaneoVersionCcp { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;
}
