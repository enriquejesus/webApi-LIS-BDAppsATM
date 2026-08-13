using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPuntointeresExt
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IdTipopuntointeres { get; set; }

    public string? City { get; set; }

    public string? County { get; set; }

    public string? State { get; set; }

    public string? Postal { get; set; }

    public string? Country { get; set; }

    public string? Size { get; set; }

    public string? Cell { get; set; }

    public int? Proximity { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }
}
