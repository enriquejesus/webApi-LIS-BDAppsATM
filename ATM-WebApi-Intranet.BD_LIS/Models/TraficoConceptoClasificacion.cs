using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoConceptoClasificacion
{
    public int IdClasificacion { get; set; }

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public int? Nivel { get; set; }

    public int? Padre { get; set; }

    public virtual ICollection<TraficoConcepto> TraficoConceptos { get; set; } = new List<TraficoConcepto>();
}
