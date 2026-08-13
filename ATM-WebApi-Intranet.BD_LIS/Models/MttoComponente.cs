using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoComponente
{
    public string IdComponente { get; set; } = null!;

    public string? Nombre { get; set; }

    public string? Descripcion { get; set; }

    public int? IdFamilia { get; set; }

    public int? IdSubfamilia { get; set; }

    public int? IdTipoArticulo { get; set; }

    public string? Etiqueta { get; set; }

    public int IdIngreso { get; set; }

    public DateTime? FechaEdoDoc { get; set; }

    public int Aceite { get; set; }

    public int? IdProductoServicio { get; set; }

    public int? IdClaveUnidad { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<AreasServicioComponenteInsumo> AreasServicioComponenteInsumos { get; set; } = new List<AreasServicioComponenteInsumo>();

    public virtual ICollection<ComprasInsumo> ComprasInsumos { get; set; } = new List<ComprasInsumo>();

    public virtual GeneralSubfamilia? GeneralSubfamilia { get; set; }

    public virtual ICollection<InventarioBienesSerD> InventarioBienesSerDs { get; set; } = new List<InventarioBienesSerD>();

    public virtual ICollection<InventarioBienesSer> InventarioBienesSers { get; set; } = new List<InventarioBienesSer>();

    public virtual ICollection<MttoDetalleOrden> MttoDetalleOrdens { get; set; } = new List<MttoDetalleOrden>();

    public virtual ICollection<MttoExpressDetalle> MttoExpressDetalles { get; set; } = new List<MttoExpressDetalle>();

    public virtual ICollection<MttoExpressUnidadDetalle> MttoExpressUnidadDetalles { get; set; } = new List<MttoExpressUnidadDetalle>();

    public virtual ICollection<MttoOrdenParte> MttoOrdenPartes { get; set; } = new List<MttoOrdenParte>();

    public virtual ICollection<MttoTarea> MttoTareas { get; set; } = new List<MttoTarea>();
}
