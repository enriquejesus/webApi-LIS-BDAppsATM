using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContPolizaSeriesdet
{
    public int IdPolizaserie { get; set; }

    public int IdConsecutivo { get; set; }

    public int NumPartida { get; set; }

    public string? ConceptoIndividual { get; set; }

    public decimal MmCargo { get; set; }

    public decimal MmAbono { get; set; }

    public string Referencia { get; set; } = null!;

    public string OpcionMenu { get; set; } = null!;

    public string IdUsuario { get; set; } = null!;

    public string Centrocosto { get; set; } = null!;

    public int IdCentrocosto { get; set; }

    public int IdCuenta { get; set; }

    public virtual ContCentrocosto1 IdCentrocostoNavigation { get; set; } = null!;

    public virtual ContCuentum IdCuentaNavigation { get; set; } = null!;

    public virtual ContPolizaSeries IdPolizaserieNavigation { get; set; } = null!;
}
