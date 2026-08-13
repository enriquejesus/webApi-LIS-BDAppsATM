using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoMonitoreo
{
    public int Registro { get; set; }

    public string? Monitorista { get; set; }

    public DateTime? FechaR { get; set; }

    public int? Status { get; set; }

    public int? Plaza { get; set; }

    public string? Flota { get; set; }

    public string? Reporte { get; set; }

    public string? Reporte2 { get; set; }

    public string? Reporte3 { get; set; }

    public int? Area { get; set; }
}
