using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoPlaza
{
    public int IdPlaza { get; set; }

    public string DescPlaza { get; set; } = null!;

    public int IdPlazaMatriz { get; set; }

    public string Matriz { get; set; } = null!;

    public string? Estado { get; set; }

    public string? Cell { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public int IdZona { get; set; }

    public string NumPlaza { get; set; } = null!;

    public string? NumPlazaext { get; set; }

    public string? Nombrext { get; set; }

    public string Estatus { get; set; } = null!;

    public byte? Nacional { get; set; }

    public int Importacion { get; set; }

    public bool Procesado { get; set; }

    public int? RadioGeocerca { get; set; }

    public int? IdIva { get; set; }

    public virtual ICollection<ConsArea> ConsAreas { get; set; } = new List<ConsArea>();

    public virtual ICollection<ConsCliente> ConsClientes { get; set; } = new List<ConsCliente>();

    public virtual ICollection<ConsFactura> ConsFacturaIdPlazadestinoNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsFactura> ConsFacturaIdPlazaorigenNavigations { get; set; } = new List<ConsFactura>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdPlazadestinoNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicitudIdPlazaorigenNavigations { get; set; } = new List<ConsSolicitud>();

    public virtual ConsSucursalplaza? ConsSucursalplaza { get; set; }

    public virtual ICollection<ConsTarifaforaneogrupoplazasdet> ConsTarifaforaneogrupoplazasdets { get; set; } = new List<ConsTarifaforaneogrupoplazasdet>();

    public virtual ICollection<ConsZonalocalplaza> ConsZonalocalplazas { get; set; } = new List<ConsZonalocalplaza>();

    public virtual ICollection<DespConvenioAnticipodet> DespConvenioAnticipodets { get; set; } = new List<DespConvenioAnticipodet>();

    public virtual ICollection<DespDañosRemolque> DespDañosRemolques { get; set; } = new List<DespDañosRemolque>();

    public virtual ICollection<DespEstacione> DespEstaciones { get; set; } = new List<DespEstacione>();

    public virtual ICollection<DespPedido> DespPedidoIdDestinoNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdOrigenNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedido> DespPedidoIdPlazaNavigations { get; set; } = new List<DespPedido>();

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglonDestinoNavigations { get; set; } = new List<DespPedidoRenglon>();

    public virtual ICollection<DespPedidoRenglon> DespPedidoRenglonOrigenNavigations { get; set; } = new List<DespPedidoRenglon>();

    public virtual ICollection<DespRemolque> DespRemolques { get; set; } = new List<DespRemolque>();

    public virtual ICollection<DespRemolquesHistoriastatus> DespRemolquesHistoriastatuses { get; set; } = new List<DespRemolquesHistoriastatus>();

    public virtual TraficoZona IdZonaNavigation { get; set; } = null!;

    public virtual ICollection<MttoUnidade> MttoUnidades { get; set; } = new List<MttoUnidade>();

    public virtual ICollection<SeguridadUsuario> SeguridadUsuarios { get; set; } = new List<SeguridadUsuario>();

    public virtual ICollection<TraficoCombustibleest> TraficoCombustibleests { get; set; } = new List<TraficoCombustibleest>();

    public virtual ICollection<TraficoConvenio> TraficoConvenioIdDestinoNavigations { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoConvenio> TraficoConvenioIdOrigenNavigations { get; set; } = new List<TraficoConvenio>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdDestinoNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoGuium> TraficoGuiumIdOrigenNavigations { get; set; } = new List<TraficoGuium>();

    public virtual ICollection<TraficoParametro> TraficoParametros { get; set; } = new List<TraficoParametro>();

    public virtual TraficoPlazaGeoreferencium? TraficoPlazaGeoreferencium { get; set; }

    public virtual ICollection<TraficoRenglonGuium> TraficoRenglonGuiumIdDestinoNavigations { get; set; } = new List<TraficoRenglonGuium>();

    public virtual ICollection<TraficoRenglonGuium> TraficoRenglonGuiumIdOrigenNavigations { get; set; } = new List<TraficoRenglonGuium>();

    public virtual ICollection<TraficoRetroactivo> TraficoRetroactivos { get; set; } = new List<TraficoRetroactivo>();

    public virtual ICollection<TraficoRutum> TraficoRutumDestinoRutaNavigations { get; set; } = new List<TraficoRutum>();

    public virtual ICollection<TraficoRutum> TraficoRutumOrigenRutaNavigations { get; set; } = new List<TraficoRutum>();

    public virtual ICollection<TraficoSerieGuium> TraficoSerieGuia { get; set; } = new List<TraficoSerieGuium>();

    public virtual ICollection<TraficoTramo> TraficoTramoIdPlazaDestinoNavigations { get; set; } = new List<TraficoTramo>();

    public virtual ICollection<TraficoTramo> TraficoTramoIdPlazaOrigenNavigations { get; set; } = new List<TraficoTramo>();
}
