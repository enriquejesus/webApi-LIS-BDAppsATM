using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LisEstatusExportasql
{
    public DateTime FechaProceso { get; set; }

    public short Spid { get; set; }

    public string Archivo { get; set; } = null!;
}
