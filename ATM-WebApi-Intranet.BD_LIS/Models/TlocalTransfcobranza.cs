using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTransfcobranza
{
    public int IdTransferencia { get; set; }

    public int NumTransferencia { get; set; }

    public DateTime FechaIngreso { get; set; }

    public DateTime FechaUltmodif { get; set; }

    public int StatusTransf { get; set; }

    public DateTime Fecha { get; set; }

    public string IdIngreso { get; set; } = null!;

    public string IdModifico { get; set; } = null!;

    public int IdAreaCobranza { get; set; }

    public int IdArea { get; set; }

    public virtual GeneralArea IdAreaCobranzaNavigation { get; set; } = null!;

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();
}
