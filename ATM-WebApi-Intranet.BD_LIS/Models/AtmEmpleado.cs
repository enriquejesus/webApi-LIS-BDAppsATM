using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class AtmEmpleado
{
    public int IdPersonal { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Estado { get; set; }
}
