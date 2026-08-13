using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalMovCargoOp
{
    public int IdCargoabono { get; set; }

    public int IdMovimiento { get; set; }

    public string DescConcepto { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public DateTime Fecha { get; set; }

    public decimal MontoConcepto { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public decimal IvaConcepto { get; set; }

    public int IdConcepto { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public int IdSolicitud { get; set; }

    public virtual TraficoConcepto IdConceptoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual TlocalMovimiento IdMovimientoNavigation { get; set; } = null!;

    public virtual TlocalSolicitud IdSolicitudNavigation { get; set; } = null!;
}
