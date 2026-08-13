using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoProducto
{
    public int IdFraccion { get; set; }

    public int IdProducto { get; set; }

    public string DescProducto { get; set; } = null!;

    public int Embalaje { get; set; }

    public decimal PesoProducto { get; set; }

    public string? Cuenta { get; set; }

    public string? Subcuenta { get; set; }

    public string FracArancel { get; set; } = null!;

    public decimal? Tempideal { get; set; }

    public string ClaveProducto { get; set; } = null!;

    public string Estatus { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public string IdModifico { get; set; } = null!;

    public DateTime FechaModifico { get; set; }

    public int IdGrupo { get; set; }

    public string? NumContrato { get; set; }

    public byte MatPeligrosoFraccion { get; set; }

    public bool Procesado { get; set; }

    public int? IdClaveUnidadPeso { get; set; }

    public int? IdProductoServicio { get; set; }

    public int? IdClaveUnidad { get; set; }

    public bool? BanderaMaterialPeligroso { get; set; }

    public int? IdMaterialPeligroso { get; set; }

    public int? IdTipoEmbalaje { get; set; }

    public int? IdFraccionArancelaria { get; set; }

    public int MaterialPeligroso { get; set; }

    public int IdProductoEquivalencia { get; set; }

    public int? IdTipoMateria { get; set; }

    public string? DescripcionTipoMateria { get; set; }

    public virtual ICollection<DespPedidoProducto> DespPedidoProductos { get; set; } = new List<DespPedidoProducto>();

    public virtual SatClaveUnidad? IdClaveUnidadNavigation { get; set; }

    public virtual SatClaveUnidadPeso? IdClaveUnidadPesoNavigation { get; set; }

    public virtual SatFraccionArancelarium? IdFraccionArancelariaNavigation { get; set; }

    public virtual TraficoProductoGrupo IdGrupoNavigation { get; set; } = null!;

    public virtual SatMaterialesPeligroso? IdMaterialPeligrosoNavigation { get; set; }

    public virtual SatProductoServicio? IdProductoServicioNavigation { get; set; }

    public virtual SatTipoEmbalaje? IdTipoEmbalajeNavigation { get; set; }

    public virtual ICollection<TlocalRenglonCartaporte> TlocalRenglonCartaportes { get; set; } = new List<TlocalRenglonCartaporte>();

    public virtual ICollection<TraficoComisionRutaProducto> TraficoComisionRutaProductos { get; set; } = new List<TraficoComisionRutaProducto>();

    public virtual ICollection<TraficoRenglonConvenio> TraficoRenglonConvenios { get; set; } = new List<TraficoRenglonConvenio>();

    public virtual ICollection<TraficoRenglonGuium> TraficoRenglonGuia { get; set; } = new List<TraficoRenglonGuium>();
}
