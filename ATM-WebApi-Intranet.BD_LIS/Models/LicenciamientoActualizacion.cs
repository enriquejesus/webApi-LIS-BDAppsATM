using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class LicenciamientoActualizacion
{
    public string Direccion { get; set; } = null!;

    public string? FechaActualizacion { get; set; }
}
