using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalSolicitudDivision
{
    public int IdTipoDivision { get; set; }

    public string Nombre { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdCliente { get; set; }

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual ICollection<TlocalConvenio> TlocalConvenios { get; set; } = new List<TlocalConvenio>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalles { get; set; } = new List<TlocalTarifaDetalle>();
}
