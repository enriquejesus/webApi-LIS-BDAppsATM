using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpAnticipoDet
{
    public int IdAnticipoDet { get; set; }

    public int IdAnticipo { get; set; }

    public int IdRecepfactdet { get; set; }

    public decimal MontoAplicadoAnt { get; set; }

    public decimal MontoIvaAnt { get; set; }

    public decimal MontoAplicadoFact { get; set; }

    public decimal MontoIvaFact { get; set; }

    public decimal MontoTipoCambioRelacion { get; set; }

    public DateTime Fecha { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string StatusAnticipoDet { get; set; } = null!;

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public DateTime? FechaCancel { get; set; }

    public int? Consideraconsulta { get; set; }

    public string? NoPolizaAntApli { get; set; }

    public DateTime? FechaContabilizadoAntApli { get; set; }

    public virtual CxpAnticipo IdAnticipoNavigation { get; set; } = null!;
}
