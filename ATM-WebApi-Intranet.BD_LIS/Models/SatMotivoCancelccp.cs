using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class SatMotivoCancelccp
{
    public int IdMotivo { get; set; }

    public string? Clave { get; set; }

    public string? Descripcion { get; set; }

    public bool? Activo { get; set; }
}
