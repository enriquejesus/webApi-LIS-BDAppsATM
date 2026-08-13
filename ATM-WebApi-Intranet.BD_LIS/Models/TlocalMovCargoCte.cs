using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalMovCargoCte
{
    public int IdCargoCte { get; set; }

    public int? IdMovimiento { get; set; }

    public decimal Monto { get; set; }

    public decimal IvaOtro { get; set; }

    public string DescOtro { get; set; } = null!;

    public int IdOtro { get; set; }

    public decimal? Cantidad { get; set; }

    public DateTime Fecha { get; set; }

    public decimal? MontoUnitario { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public int StatusCargo { get; set; }

    public string? IdModifico { get; set; }

    public DateTime? FechaUltmodif { get; set; }

    public int IdSolicitud { get; set; }

    public decimal RetencionOtro { get; set; }

    public int IdTipocpac { get; set; }

    public int? NoGuia { get; set; }

    public int? IdAreaGuia { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public string Observaciones { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario? IdModificoNavigation { get; set; }

    public virtual TlocalMovimiento? IdMovimientoNavigation { get; set; }

    public virtual TraficoFactOtro IdOtroNavigation { get; set; } = null!;

    public virtual TlocalSolicitud IdSolicitudNavigation { get; set; } = null!;
}
