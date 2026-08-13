using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class FiscalFacturaretencione
{
    public int IdConcepto { get; set; }

    public string? DescConcepto { get; set; }

    public int IdRetencion { get; set; }

    public int TipoMonto { get; set; }
}
