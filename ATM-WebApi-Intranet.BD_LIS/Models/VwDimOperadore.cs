using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VwDimOperadore
{
    public int IdPersonal { get; set; }

    public string NombreOperador { get; set; } = null!;

    public string? Estado { get; set; }
}
