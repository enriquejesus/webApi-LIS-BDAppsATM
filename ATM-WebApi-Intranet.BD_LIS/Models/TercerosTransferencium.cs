using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosTransferencium
{
    public int NoTransferencia { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaModifico { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<TercerosTransferenciapago> TercerosTransferenciapagos { get; set; } = new List<TercerosTransferenciapago>();
}
