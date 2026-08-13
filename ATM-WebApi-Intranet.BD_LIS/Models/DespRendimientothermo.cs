using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespRendimientothermo
{
    public int IdRendthermo { get; set; }

    public decimal TempIni { get; set; }

    public decimal TempFin { get; set; }

    public decimal RendEsperado { get; set; }

    public int IdTipothermo { get; set; }

    public decimal RendTolerancia { get; set; }

    public virtual DespTipothermo IdTipothermoNavigation { get; set; } = null!;
}
