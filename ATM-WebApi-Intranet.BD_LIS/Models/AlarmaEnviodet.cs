using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AlarmaEnviodet
{
    public string? Expresion { get; set; }

    public string Valor { get; set; } = null!;

    public int IdAlarmaFiltro { get; set; }

    public int IdAlarma { get; set; }

    public virtual AlarmaEnvio IdAlarmaNavigation { get; set; } = null!;
}
