using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PresupGastosSector
{
    public int IdSubsector { get; set; }

    public int Renglon { get; set; }

    public int? IdIndicador { get; set; }

    public decimal Monto { get; set; }

    public string? TipoGasto { get; set; }

    public decimal? FctorGasto { get; set; }

    public decimal? Cantidad { get; set; }

    public virtual PresupIndicador? IdIndicadorNavigation { get; set; }

    public virtual TraficoSubsector IdSubsectorNavigation { get; set; } = null!;
}
