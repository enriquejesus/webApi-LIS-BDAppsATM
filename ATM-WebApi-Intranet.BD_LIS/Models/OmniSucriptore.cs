using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class OmniSucriptore
{
    public string? CompañiaAuten { get; set; }

    public int? Suscriptor { get; set; }

    public int? Transaccion { get; set; }
}
