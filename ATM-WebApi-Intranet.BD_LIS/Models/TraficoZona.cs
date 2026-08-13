using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoZona
{
    public int IdZona { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<TraficoPlaza> TraficoPlazas { get; set; } = new List<TraficoPlaza>();
}
