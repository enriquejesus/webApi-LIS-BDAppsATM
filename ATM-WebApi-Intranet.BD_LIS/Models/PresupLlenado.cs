using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupLlenado
{
    public int IdPresupuesto { get; set; }

    public string? Area { get; set; }

    public int IdArea { get; set; }

    public int Ejercicio { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Descripcion { get; set; }

    public string? Observaciones { get; set; }

    public string? Status { get; set; }

    public decimal? IndBase { get; set; }

    public virtual ICollection<PresupAjuste> PresupAjustes { get; set; } = new List<PresupAjuste>();

    public virtual ICollection<PresupLlenadoDet> PresupLlenadoDets { get; set; } = new List<PresupLlenadoDet>();

    public virtual ICollection<PresupMtto> PresupMttos { get; set; } = new List<PresupMtto>();
}
