using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalGasto
{
    public int IdGasto { get; set; }

    public int IdEntrega { get; set; }

    public DateTime FechaComp { get; set; }

    public int IdArea { get; set; }

    public string NumGasto { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public decimal MontoComprobado { get; set; }

    public decimal IvaComprobado { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public virtual TlocalEntrega IdEntregaNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual ICollection<TlocalGastodet> TlocalGastodets { get; set; } = new List<TlocalGastodet>();
}
