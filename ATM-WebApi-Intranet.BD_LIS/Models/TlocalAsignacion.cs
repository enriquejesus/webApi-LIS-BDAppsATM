using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalAsignacion
{
    public int IdSolasign { get; set; }

    public string? IdUnidad { get; set; }

    public DateTime FechaProg { get; set; }

    public string? IdIngreso { get; set; }

    public int? StatusAsignacion { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public int SeguimientoActual { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public int CasoEspecial { get; set; }

    public decimal PercepcionAsignada { get; set; }

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual MttoUnidade? IdUnidadNavigation { get; set; }

    public virtual ICollection<TlocalAsignacionmov> TlocalAsignacionmovs { get; set; } = new List<TlocalAsignacionmov>();

    public virtual ICollection<TlocalSolicitud> IdSolicituds { get; set; } = new List<TlocalSolicitud>();
}
