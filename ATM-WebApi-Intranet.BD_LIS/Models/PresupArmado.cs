using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupArmado
{
    public int IdArmado { get; set; }

    public string? IdUnidad { get; set; }

    public int? IdArea { get; set; }

    public string? IdRem1 { get; set; }

    public string? IdRem2 { get; set; }

    public string? IdDolly { get; set; }

    public int? NoEjes { get; set; }

    public string? TipoViaje { get; set; }

    public virtual ICollection<TraficoSector> IdSectors { get; set; } = new List<TraficoSector>();
}
