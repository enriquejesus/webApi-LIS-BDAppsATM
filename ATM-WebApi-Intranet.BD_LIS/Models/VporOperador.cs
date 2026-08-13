using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VporOperador
{
    public int IdPersonal { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Photo { get; set; }
}
