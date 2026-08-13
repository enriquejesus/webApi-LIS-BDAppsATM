using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasAutorizacionNivele
{
    public int? IdArea { get; set; }

    public int? IdDepto { get; set; }

    public int IdNivel { get; set; }

    public int? Consecutivo { get; set; }

    public string? Tipo { get; set; }

    public decimal? Monto { get; set; }

    public string? Status { get; set; }

    public virtual ICollection<ComprasAutorizacionNivelesUsuario> ComprasAutorizacionNivelesUsuarios { get; set; } = new List<ComprasAutorizacionNivelesUsuario>();

    public virtual ICollection<ComprasOrdenAutorizacione> ComprasOrdenAutorizaciones { get; set; } = new List<ComprasOrdenAutorizacione>();
}
