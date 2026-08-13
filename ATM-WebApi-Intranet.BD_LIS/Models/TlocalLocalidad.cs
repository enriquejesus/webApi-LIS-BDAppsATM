using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalLocalidad
{
    public int IdLocalidad { get; set; }

    public string Nombre { get; set; } = null!;

    public string Direccion { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public string Fax { get; set; } = null!;

    public string Contacto { get; set; } = null!;

    public int IdArea { get; set; }

    public int Id { get; set; }

    public int IdCliente { get; set; }

    public virtual GeneralArea IdAreaNavigation { get; set; } = null!;

    public virtual TraficoCliente IdClienteNavigation { get; set; } = null!;

    public virtual DespPuntointere IdNavigation { get; set; } = null!;

    public virtual ICollection<TlocalConvenio> TlocalConvenioIdDestinoNavigations { get; set; } = new List<TlocalConvenio>();

    public virtual ICollection<TlocalConvenio> TlocalConvenioIdOrigenNavigations { get; set; } = new List<TlocalConvenio>();

    public virtual ICollection<TlocalDistancia> TlocalDistanciaLocalidadDestinoNavigations { get; set; } = new List<TlocalDistancia>();

    public virtual ICollection<TlocalDistancia> TlocalDistanciaLocalidadOrigenNavigations { get; set; } = new List<TlocalDistancia>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdDestinoNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicitudIdOrigenNavigations { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalleIdDestinoNavigations { get; set; } = new List<TlocalTarifaDetalle>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalleIdOrigenNavigations { get; set; } = new List<TlocalTarifaDetalle>();
}
