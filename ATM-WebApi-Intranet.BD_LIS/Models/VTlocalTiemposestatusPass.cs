using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VTlocalTiemposestatusPass
{
    public int IdMovimiento { get; set; }

    public int IdStatus { get; set; }

    public int? Minutos { get; set; }

    public DateTime FIniMov { get; set; }

    public DateTime? FFinMov { get; set; }
}
