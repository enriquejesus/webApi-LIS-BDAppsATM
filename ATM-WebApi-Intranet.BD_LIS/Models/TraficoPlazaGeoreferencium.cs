using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoPlazaGeoreferencium
{
    public int IdPlaza { get; set; }

    public string Etiqueta { get; set; } = null!;

    public decimal? Lonpos { get; set; }

    public decimal? Latpos { get; set; }

    public int TiempoIsocrona { get; set; }

    public virtual TraficoPlaza IdPlazaNavigation { get; set; } = null!;
}
