using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupAjuste
{
    public int IdAjuste { get; set; }

    public string? NumAjuste { get; set; }

    public int IdPresupuesto { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Observaciones { get; set; }

    public decimal? MontoAjuste { get; set; }

    public string? Status { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual PresupLlenado IdPresupuestoNavigation { get; set; } = null!;

    public virtual ICollection<PresupLlenadoDet> PresupLlenadoDets { get; set; } = new List<PresupLlenadoDet>();
}
