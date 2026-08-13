using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoMedidor
{
    public string IdUnidad { get; set; } = null!;

    public int NoMedidor { get; set; }

    public int? Estado { get; set; }

    public DateTime? FechaEstado { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int? IdAutorizo { get; set; }

    public DateTime? Fecha { get; set; }

    public int? KmsInicio { get; set; }

    public int? KmsAcumulados { get; set; }

    public decimal? HrsInicio { get; set; }

    public decimal? HrsAcumuladas { get; set; }

    public string? KmsHrs { get; set; }

    public decimal? KmshrsMedidorant { get; set; }

    public string? Observaciones { get; set; }

    public int KmsMedidorant { get; set; }

    public decimal HrsMedidorant { get; set; }

    public virtual MttoUnidade IdUnidadNavigation { get; set; } = null!;
}
