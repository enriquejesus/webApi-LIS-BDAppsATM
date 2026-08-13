using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSegaccione
{
    public int IdAccion { get; set; }

    public string? Nombre { get; set; }

    public string Descripcion { get; set; } = null!;
}
