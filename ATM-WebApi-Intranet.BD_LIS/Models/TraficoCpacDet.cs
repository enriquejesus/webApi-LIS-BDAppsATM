using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCpacDet
{
    public int IdCpac { get; set; }

    public DateTime FechaInicial { get; set; }

    public DateTime? FechaFinal { get; set; }

    public decimal Factor { get; set; }

    public virtual TraficoCpac IdCpacNavigation { get; set; } = null!;
}
