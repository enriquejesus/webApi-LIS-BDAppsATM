using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoMovimientosMe
{
    public int IdMov { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public string? IdUsuario { get; set; }

    public DateTime? FechaMovimiento { get; set; }

    public string? DescMovimiento { get; set; }

    public int? ClasificacionDoc { get; set; }
}
