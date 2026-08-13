using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosRentasig
{
    public int IdRentasig { get; set; }

    public int IdRentacontrato { get; set; }

    public DateTime Fecha { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string? Observaciones { get; set; }

    public string? IdIngreso { get; set; }

    public virtual TercerosRentacontrato IdRentacontratoNavigation { get; set; } = null!;

    public virtual ICollection<TercerosRentasigRenglon> TercerosRentasigRenglons { get; set; } = new List<TercerosRentasigRenglon>();
}
