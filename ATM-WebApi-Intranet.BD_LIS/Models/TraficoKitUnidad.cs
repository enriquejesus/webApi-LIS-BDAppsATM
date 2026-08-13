using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoKitUnidad
{
    public string NoKit { get; set; } = null!;

    public string UnidadMotriz { get; set; } = null!;

    public string IdRem1 { get; set; } = null!;

    public string? IdDolly { get; set; }

    public string? IdRem2 { get; set; }

    public DateTime FechaVenc { get; set; }

    public DateTime FechaCalib { get; set; }

    public decimal CapEquipo { get; set; }

    public string Disponible { get; set; } = null!;

    public int IdArea { get; set; }

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();
}
