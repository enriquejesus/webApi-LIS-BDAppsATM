using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LissystemCompatibilityRule
{
    public int IdLissystem { get; set; }

    public string Nombre { get; set; } = null!;

    public string IdVersion { get; set; } = null!;

    public DateTime Fecha { get; set; }
}
