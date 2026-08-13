using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPuntointeresdet
{
    public int Id { get; set; }

    public int LmId { get; set; }

    public int Primaria { get; set; }

    public int? TechNo { get; set; }

    public int? Refinecnt { get; set; }

    public int? Eventcnt { get; set; }

    public decimal Latdecdeg { get; set; }

    public decimal Longdecdeg { get; set; }

    public int? Tolerance { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual DespPuntointere Lm { get; set; } = null!;
}
