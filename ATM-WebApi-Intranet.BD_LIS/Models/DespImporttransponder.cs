using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespImporttransponder
{
    public int NoConsecutivo { get; set; }

    public int NoAntena { get; set; }

    public string IdTransponder { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public DateTime HoraRegistro { get; set; }
}
