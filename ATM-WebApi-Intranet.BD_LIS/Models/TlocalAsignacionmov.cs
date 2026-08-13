using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalAsignacionmov
{
    public int IdAsignmov { get; set; }

    public int? IdSolasign { get; set; }

    public int? IdMovimiento { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual TlocalMovimiento? IdMovimientoNavigation { get; set; }

    public virtual TlocalAsignacion? IdSolasignNavigation { get; set; }
}
