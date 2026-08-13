using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespStatus
{
    public int IdStatus { get; set; }

    public string? Nombre { get; set; }

    public int? Colorr { get; set; }

    public int? Colorg { get; set; }

    public int? Colorb { get; set; }

    public string Requerido { get; set; } = null!;

    public string TipoStatus { get; set; } = null!;

    public string? ClaveEstatus { get; set; }
}
