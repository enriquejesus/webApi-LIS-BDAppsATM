using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoOrdenParte
{
    public int IdArea { get; set; }

    public int IdOrden { get; set; }

    public int Consecutivo { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string IdComponente { get; set; } = null!;

    public int Cantidad { get; set; }

    public DateTime FechaCantidad { get; set; }

    public int Surtido { get; set; }

    public DateTime FechaSurtido { get; set; }

    public decimal? Importe { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdDpto { get; set; }

    public int SolicitudEnviada { get; set; }

    public int IdRequisicionExterno { get; set; }

    public int Sequence { get; set; }

    public int IdDetalleOrden { get; set; }

    public virtual MttoComponente IdComponenteNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual ComprasInsumo IdInsumoNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdModificoNavigation { get; set; } = null!;
}
