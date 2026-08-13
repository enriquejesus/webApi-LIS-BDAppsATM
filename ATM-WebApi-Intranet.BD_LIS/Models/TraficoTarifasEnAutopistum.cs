using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTarifasEnAutopistum
{
    public int IdTramo { get; set; }

    public int NoDeEjes { get; set; }

    public decimal Tarifas { get; set; }

    public int IdCaseta { get; set; }

    public decimal? TiempoRecorrido { get; set; }

    public virtual TraficoTramo IdTramoNavigation { get; set; } = null!;
}
