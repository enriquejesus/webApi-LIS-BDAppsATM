using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoSalarioZona
{
    public int IdArea { get; set; }

    public int IdCategoria { get; set; }

    public decimal MontoSalario { get; set; }

    public decimal Imss { get; set; }
}
