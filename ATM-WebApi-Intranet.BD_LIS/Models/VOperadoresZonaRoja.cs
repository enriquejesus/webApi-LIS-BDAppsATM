using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class VOperadoresZonaRoja
{
    public int? Num { get; set; }

    public string Operador { get; set; } = null!;

    public string AreaOperador { get; set; } = null!;

    public string DeptoOperador { get; set; } = null!;

    public string CatOperador { get; set; } = null!;

    public string? Licencia1 { get; set; }

    public string? Licencia2 { get; set; }

    public string? Licencia3 { get; set; }

    public DateTime? VenceLicencia1 { get; set; }

    public DateTime? VenceLicencia2 { get; set; }

    public DateTime? VenceLicencia3 { get; set; }

    public string Concepto { get; set; } = null!;

    public string AreaDoc { get; set; } = null!;

    public string? Folio { get; set; }

    public DateTime? FechaDoc { get; set; }

    public decimal? Importe { get; set; }

    public string? Observaciones { get; set; }
}
