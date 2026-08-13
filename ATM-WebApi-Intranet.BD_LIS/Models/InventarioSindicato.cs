using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSindicato
{
    public int IdPersonal { get; set; }

    public string? NumEmpleado { get; set; }

    public string? Nombre { get; set; }

    public DateTime? FechaAlta { get; set; }

    public DateTime? FechaBaja { get; set; }

    public string? Activo { get; set; }
}
