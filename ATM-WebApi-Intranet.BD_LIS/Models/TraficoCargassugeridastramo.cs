using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCargassugeridastramo
{
    public int IdCargasugerida { get; set; }

    public int IdConsecutivo { get; set; }

    public int Secuencia { get; set; }

    public int IdTramo { get; set; }

    public int DireccionTramo { get; set; }

    public int Ramal { get; set; }

    public virtual TraficoCargassugerida IdCargasugeridaNavigation { get; set; } = null!;

    public virtual TraficoTramo IdTramoNavigation { get; set; } = null!;
}
