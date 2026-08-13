using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGpogasto
{
    public int IdGpogasto { get; set; }

    public string DescGpogasto { get; set; } = null!;

    public int TipoDistribucion { get; set; }

    public string Status { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public virtual ICollection<TraficoConcepto> TraficoConceptos { get; set; } = new List<TraficoConcepto>();
}
