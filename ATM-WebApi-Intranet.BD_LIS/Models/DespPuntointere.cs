using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class DespPuntointere
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int IdTipopuntointeres { get; set; }

    public string? City { get; set; }

    public string? County { get; set; }

    public string? State { get; set; }

    public string? Postal { get; set; }

    public string? Country { get; set; }

    public string? Size { get; set; }

    public string? Cell { get; set; }

    public int? Proximity { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? IdModifica { get; set; }

    public DateTime? FechaModifica { get; set; }

    public int IdCaseta { get; set; }

    public string Identificador { get; set; } = null!;

    public virtual ICollection<DespPuntointeresdet> DespPuntointeresdets { get; set; } = new List<DespPuntointeresdet>();

    public virtual ICollection<DespTiposegdetEjecutor> DespTiposegdetEjecutors { get; set; } = new List<DespTiposegdetEjecutor>();

    public virtual TraficoCasetum IdCasetaNavigation { get; set; } = null!;

    public virtual DespTipopuntointere IdTipopuntointeresNavigation { get; set; } = null!;

    public virtual ICollection<TlocalBitacoramov> TlocalBitacoramovs { get; set; } = new List<TlocalBitacoramov>();

    public virtual ICollection<TlocalLocalidad> TlocalLocalidads { get; set; } = new List<TlocalLocalidad>();

    public virtual ICollection<TlocalPuentesPuntosintere> TlocalPuentesPuntosinteres { get; set; } = new List<TlocalPuentesPuntosintere>();
}
