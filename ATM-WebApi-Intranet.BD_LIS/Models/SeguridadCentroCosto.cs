using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SeguridadCentroCosto
{
    public int IdArea { get; set; }

    public int IdDepto { get; set; }

    public string IdGrupo { get; set; } = null!;
}
