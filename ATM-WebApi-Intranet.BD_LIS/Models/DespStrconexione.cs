using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespStrconexione
{
    public int IdArea { get; set; }

    public string StrConn { get; set; } = null!;

    public int IdAreaServer { get; set; }

    public string? Basedatos { get; set; }

    public string? Server { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdCompania { get; set; }
}
