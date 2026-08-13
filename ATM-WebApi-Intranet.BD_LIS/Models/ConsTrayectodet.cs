using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsTrayectodet
{
    public int IdTrayectodet { get; set; }

    public string Ciclo { get; set; } = null!;

    public int IdRecorrido { get; set; }

    public int IdTrayecto { get; set; }

    public int IdSucursalsube { get; set; }

    public int IdSucursalbaja { get; set; }

    public string Tiempoestimado { get; set; } = null!;

    public int Orden { get; set; }

    public virtual ConsRecorrido IdRecorridoNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalbajaNavigation { get; set; } = null!;

    public virtual GeneralArea IdSucursalsubeNavigation { get; set; } = null!;

    public virtual ConsTrayecto IdTrayectoNavigation { get; set; } = null!;
}
