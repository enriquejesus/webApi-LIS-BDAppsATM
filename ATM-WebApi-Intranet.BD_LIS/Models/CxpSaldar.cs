using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpSaldar
{
    public int IdFolio { get; set; }

    public int IdArea { get; set; }

    public string? StatusDoc { get; set; }

    public int? IdProveedor { get; set; }

    public DateTime? FechaDoc { get; set; }

    public DateTime? FechaCancelacion { get; set; }

    public string? NoPoliza { get; set; }

    public DateTime? FechaContabilizado { get; set; }

    public string? NoPolizaCancel { get; set; }

    public DateTime? FechaContabilizadoCancel { get; set; }

    public int? TipoAplicacion { get; set; }

    public int? IdAreaDoc { get; set; }

    public int? IdDoc { get; set; }

    public string? NumDoc { get; set; }

    public string? ObservacionesSaldo { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int IdMultiEmpresa { get; set; }

    public virtual ICollection<CxpSaldarDet> CxpSaldarDets { get; set; } = new List<CxpSaldarDet>();
}
