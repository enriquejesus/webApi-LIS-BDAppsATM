using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalConvenio
{
    public int IdConvenio { get; set; }

    public string NumConvenio { get; set; } = null!;

    public string? Nombre { get; set; }

    public int IdCliente { get; set; }

    public int IdTipoMovimiento { get; set; }

    public int IdOrigen { get; set; }

    public int IdDestino { get; set; }

    public string TipoServ { get; set; } = null!;

    public int IdTipoDivision { get; set; }

    public int IdTipoUnidad { get; set; }

    public int IdAgentead { get; set; }

    public int Prioridad { get; set; }

    public int NoGuia { get; set; }

    public decimal Peso { get; set; }

    public int MovimientoVacio { get; set; }

    public string Estatus { get; set; } = null!;

    public int IdArea { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public virtual TlocalLocalidad IdDestinoNavigation { get; set; } = null!;

    public virtual TlocalLocalidad IdOrigenNavigation { get; set; } = null!;

    public virtual TlocalSolicitudDivision IdTipoDivisionNavigation { get; set; } = null!;

    public virtual TlocalTipomov IdTipoMovimientoNavigation { get; set; } = null!;

    public virtual TlocalSolicitudTipoUnidad IdTipoUnidadNavigation { get; set; } = null!;

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();
}
