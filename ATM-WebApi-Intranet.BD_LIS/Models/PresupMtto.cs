using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupMtto
{
    public int IdPresupuesto { get; set; }

    public int Renglon { get; set; }

    public int? IdPeriodo { get; set; }

    public string? IdUnidad { get; set; }

    public string? IdServicio { get; set; }

    public int? KmsHrs { get; set; }

    public virtual PresupLlenado IdPresupuestoNavigation { get; set; } = null!;
}
