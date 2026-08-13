using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTipoPercepcion
{
    public int IdTipoPercepcion { get; set; }

    public string DescPercepcion { get; set; } = null!;
}
