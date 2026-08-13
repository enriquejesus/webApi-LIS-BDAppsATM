using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespSchneider
{
    public string IdRemolque { get; set; } = null!;

    public string? ClienteImport { get; set; }

    public string? PlazaImport { get; set; }

    public string? Fecha { get; set; }

    public string? FechaRealViajeImpo { get; set; }

    public string? FDesiniReal { get; set; }

    public string? FDesfinReal { get; set; }

    public string? ClienteExport { get; set; }

    public string? PlazaExport { get; set; }

    public string? FCariniReal { get; set; }

    public string? FechaRealViajeExpo { get; set; }

    public string? FechaRealFinViaje { get; set; }

    public string? NumTransportistaimpo { get; set; }

    public string? NumTransportistaiexpo { get; set; }

    public string Fecha1 { get; set; } = null!;
}
