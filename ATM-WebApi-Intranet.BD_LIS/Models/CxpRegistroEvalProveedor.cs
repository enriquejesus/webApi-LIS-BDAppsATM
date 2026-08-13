using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CxpRegistroEvalProveedor
{
    public int IdRegistro { get; set; }

    public int IdRecepfact { get; set; }

    public int IdRecepfactdet { get; set; }

    public int IdProveedor { get; set; }

    public decimal PuntosAcumulados { get; set; }

    public decimal PorcentajeEval { get; set; }

    public string Estatus { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaModifico { get; set; }

    public string? IdModifico { get; set; }

    public virtual ICollection<CxpRegistroEvalProveedorDet> CxpRegistroEvalProveedorDets { get; set; } = new List<CxpRegistroEvalProveedorDet>();

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual CxpRecepfact IdRecepfactNavigation { get; set; } = null!;

    public virtual CxpRecepfactDet IdRecepfactdetNavigation { get; set; } = null!;
}
