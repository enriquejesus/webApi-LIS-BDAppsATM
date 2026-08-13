using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TercerosIngresoPerm
{
    public int IdIngreso { get; set; }

    public string DescIngreso { get; set; } = null!;

    public int? IvaIngreso { get; set; }

    public string? Clasificacion { get; set; }

    public int RetIngreso { get; set; }

    public int? IdIva { get; set; }

    public int IdCxp { get; set; }

    public virtual ICollection<TercerosIngresoCpago> TercerosIngresoCpagos { get; set; } = new List<TercerosIngresoCpago>();

    public virtual ICollection<TraficoGuiaOtroPermisionario> TraficoGuiaOtroPermisionarios { get; set; } = new List<TraficoGuiaOtroPermisionario>();
}
