using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSolicitudTipoUnidad
{
    public int IdTipoUnidad { get; set; }

    public string Nombre { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public string Tipo { get; set; } = null!;

    public int IndicaRemolque { get; set; }

    public virtual ICollection<TlocalConvenio> TlocalConvenios { get; set; } = new List<TlocalConvenio>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdTipoRemolqueNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdTipoUnidadNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalleIdTipoRemolqueNavigations { get; set; } = new List<TlocalTarifaDetalle>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalleIdTipoUnidadNavigations { get; set; } = new List<TlocalTarifaDetalle>();
}
