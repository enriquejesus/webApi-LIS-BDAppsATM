using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoCasetaxml
{
    public int IdCaseta { get; set; }

    public int IdRuta { get; set; }

    public int Consecutivo { get; set; }

    public string? NombreCaseta { get; set; }

    public decimal? CostoCaseta { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
