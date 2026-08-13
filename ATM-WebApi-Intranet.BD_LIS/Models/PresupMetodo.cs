using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupMetodo
{
    public int IdMetodo { get; set; }

    public string? Descripcion { get; set; }

    public string? Nombre { get; set; }
}
