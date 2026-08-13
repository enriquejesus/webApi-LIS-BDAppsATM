using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CParametro
{
    public int IdCaja { get; set; }

    public int? ConsecutivoValeProv { get; set; }

    public int? ConsecutivoAcuse { get; set; }

    public int? ConsecutivoReposicion { get; set; }

    public int? AnioTrabajo { get; set; }

    public int? ConsecutivoPoliza { get; set; }

    public virtual CCaja IdCajaNavigation { get; set; } = null!;
}
