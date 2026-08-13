using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcontableAgrupador
{
    public int IdAgrupador { get; set; }

    public int IdModulo { get; set; }

    public string? DescripcionAgrupador { get; set; }

    public int IdActividad { get; set; }

    public int IdAccionInicial { get; set; }

    public int IdAccionFinal { get; set; }

    public string? EstatusAgrupador { get; set; }

    public virtual ICollection<LisAgrupadorTipoPoliza> LisAgrupadorTipoPolizas { get; set; } = new List<LisAgrupadorTipoPoliza>();
}
