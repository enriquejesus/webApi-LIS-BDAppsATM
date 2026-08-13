using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwAtmScoreViaje
{
    public int NoViaje { get; set; }

    public int? ScoreAtm { get; set; }

    public int? ScoreCliente { get; set; }

    public int? ScoreGeneral { get; set; }

    public string Diagnostico { get; set; } = null!;

    public string DiagnosticoDetalle { get; set; } = null!;
}
