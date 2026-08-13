using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsSolicitudtrayecto
{
    public int IdSoltray { get; set; }

    public int IdSolicitud { get; set; }

    public string Ciclo { get; set; } = null!;

    public int Status { get; set; }

    public DateTime FechaSalidamaxima { get; set; }

    public int IdRecorrido { get; set; }

    public int IdSucursalsubirprog { get; set; }

    public int IdSucursalbajarprog { get; set; }

    public int IdSucursalsubirreal { get; set; }

    public int IdSucursalbajarreal { get; set; }

    public int Orden { get; set; }

    public virtual ConsRecorrido IdRecorridoNavigation { get; set; } = null!;

    public virtual ConsSolicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalbajarprogNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalbajarrealNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalsubirprogNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalsubirrealNavigation { get; set; } = null!;
}
