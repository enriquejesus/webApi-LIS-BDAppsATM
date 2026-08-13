using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasAutorizacion
{
    public int IdArea { get; set; }

    public int NoFirma { get; set; }

    public string Descripcion { get; set; } = null!;

    public int? IdTipoorden { get; set; }

    public int? NoSmmin { get; set; }

    public int? NoSmmax { get; set; }

    public decimal? Montomin { get; set; }

    public decimal? Montomax { get; set; }

    public int? Tipo { get; set; }

    public virtual ICollection<ComprasAutorizaciondet> ComprasAutorizaciondets { get; set; } = new List<ComprasAutorizaciondet>();
}
