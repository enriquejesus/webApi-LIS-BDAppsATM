using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VClaveSubFamilium
{
    public string? Clave { get; set; }

    public int IdArticulo { get; set; }

    public int IdFamilia { get; set; }

    public int IdSubfamilia { get; set; }
}
