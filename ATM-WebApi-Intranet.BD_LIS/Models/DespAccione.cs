using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespAccione
{
    public int IdAccion { get; set; }

    public int? Tipo { get; set; }

    public int? IdMacro { get; set; }
}
