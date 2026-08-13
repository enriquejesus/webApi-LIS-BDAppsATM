using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TlocalTipomov
{
    public int IdTipoMovimiento { get; set; }

    public int IdTipoSeg { get; set; }

    public string NombreCorto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Status { get; set; } = null!;

    public int Conseguimiento { get; set; }

    public int TipoServicio { get; set; }

    public int CargadoVacio { get; set; }

    public string? Segmento1 { get; set; }

    public string? Segmento2 { get; set; }

    public int Id { get; set; }

    public virtual ICollection<DespPedido> DespPedidos { get; set; } = new List<DespPedido>();

    public virtual TlocalTiposeg IdTipoSegNavigation { get; set; } = null!;

    public virtual ICollection<TlocalConvenio> TlocalConvenios { get; set; } = new List<TlocalConvenio>();

    public virtual ICollection<TlocalDistancia> TlocalDistancia { get; set; } = new List<TlocalDistancia>();

    public virtual ICollection<TlocalMovimiento> TlocalMovimientos { get; set; } = new List<TlocalMovimiento>();

    public virtual ICollection<TlocalSolicitud> TlocalSolicituds { get; set; } = new List<TlocalSolicitud>();

    public virtual ICollection<TlocalSueldoDet> TlocalSueldoDets { get; set; } = new List<TlocalSueldoDet>();

    public virtual ICollection<TlocalTarifaDetalle> TlocalTarifaDetalles { get; set; } = new List<TlocalTarifaDetalle>();

    public virtual ICollection<TlocalTarifa> TlocalTarifas { get; set; } = new List<TlocalTarifa>();
}
