using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTarifaDetalle
{
    public int IdTipoTarifaDetalle { get; set; }

    public int IdTarifa { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public int IdTipoUnidad { get; set; }

    public int IdTipoDivision { get; set; }

    public decimal MontoTarifa { get; set; }

    public int IdTipoMoneda { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdTipocarga { get; set; }

    public int IdTipoRemolque { get; set; }

    public int IdPuenteSol { get; set; }

    public int IdClasificacionmov { get; set; }

    public virtual TlocalClasificacionmov IdClasificacionmovNavigation { get; set; } = null!;

    public virtual TlocalLocalidad IdDestinoNavigation { get; set; } = null!;

    public virtual TlocalLocalidad IdOrigenNavigation { get; set; } = null!;

    public virtual TlocalPuente IdPuenteSolNavigation { get; set; } = null!;

    public virtual TlocalTipoTarifa IdTarifaNavigation { get; set; } = null!;

    public virtual TlocalSolicitudDivision IdTipoDivisionNavigation { get; set; } = null!;

    public virtual ComprasTipoMonedum IdTipoMonedaNavigation { get; set; } = null!;

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;

    public virtual TlocalSolicitudTipoUnidad IdTipoRemolqueNavigation { get; set; } = null!;

    public virtual TlocalSolicitudTipoUnidad IdTipoUnidadNavigation { get; set; } = null!;

    public virtual TlocalTipocarga IdTipocargaNavigation { get; set; } = null!;
}
