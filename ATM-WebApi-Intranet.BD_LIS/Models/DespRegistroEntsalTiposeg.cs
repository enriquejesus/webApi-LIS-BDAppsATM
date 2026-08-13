using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRegistroEntsalTiposeg
{
    public int IdConsecutivo { get; set; }

    public int IdEstacion { get; set; }

    public string Tipo { get; set; } = null!;

    public int IdSeguimiento { get; set; }

    public int StatusIni { get; set; }

    public int? StatusFin { get; set; }

    public virtual DespEstacione IdEstacionNavigation { get; set; } = null!;

    public virtual DespSeguimiento IdSeguimientoNavigation { get; set; } = null!;
}
