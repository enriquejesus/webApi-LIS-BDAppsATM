using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ComprasInsumo
{
    public string IdInsumo { get; set; } = null!;

    public int IdConcepto { get; set; }

    public int IdArticulo { get; set; }

    public string Descripcion { get; set; } = null!;

    public int IdFamilia { get; set; }

    public string UnidadMedida { get; set; } = null!;

    public decimal? PrecioTotal { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Controlado { get; set; }

    public string? ClaveFabrica { get; set; }

    public int IdSubfamilia { get; set; }

    public DateTime? FAlta { get; set; }

    public string? IdIngreso { get; set; }

    public int? ImpNegocio { get; set; }

    public int? RiesAbast { get; set; }

    public int? RanqConcept1 { get; set; }

    public int? RanqConcept2 { get; set; }

    public int? RanqConcept3 { get; set; }

    public int? RanqConcept4 { get; set; }

    public int? RanqConcept5 { get; set; }

    public int? IdTipoMoneda { get; set; }

    public string SegundaUm { get; set; } = null!;

    public decimal ConversionUm { get; set; }

    public string? RedondeoUm { get; set; }

    public int? IdTipoinsumo { get; set; }

    public int? IdGrupoinsumo { get; set; }

    public int? IdSubgrupoinsumo { get; set; }

    public int? Redondeo { get; set; }

    public int Estatus { get; set; }

    public DateTime? FechaBaja { get; set; }

    public string? IdIngresobaja { get; set; }

    public string? Observaciones { get; set; }

    public string? Comodin { get; set; }

    public int? IdFabricante { get; set; }

    public string? IdComponente { get; set; }

    public int? TiempoGarantia { get; set; }

    public int? Obsoleto { get; set; }

    public int? PermiteAgrupar { get; set; }

    public int AddSolReqOtro { get; set; }

    public int? IdProductoServicio { get; set; }

    public int? IdClaveUnidad { get; set; }

    public int ValidaXArea { get; set; }

    public string? IdMarca { get; set; }

    public int? IdTipo { get; set; }

    public int? IdMedida { get; set; }

    public int CargoUnidad { get; set; }

    public int ReporteConsumo { get; set; }

    public virtual ICollection<AreasServicioComponenteInsumo> AreasServicioComponenteInsumos { get; set; } = new List<AreasServicioComponenteInsumo>();

    public virtual ICollection<ComprasOrdenDetalle> ComprasOrdenDetalles { get; set; } = new List<ComprasOrdenDetalle>();

    public virtual ICollection<ComprasProvinsumo> ComprasProvinsumos { get; set; } = new List<ComprasProvinsumo>();

    public virtual ICollection<ComprasSolicituddet> ComprasSolicituddets { get; set; } = new List<ComprasSolicituddet>();

    public virtual GeneralSubfamilia GeneralSubfamilia { get; set; } = null!;

    public virtual MttoComponente? IdComponenteNavigation { get; set; }

    public virtual PresupuestoCptosCosto IdConceptoNavigation { get; set; } = null!;

    public virtual MttoFabricante? IdFabricanteNavigation { get; set; }

    public virtual LlantasMarca? IdMarcaNavigation { get; set; }

    public virtual ICollection<InventarioAlmacen> InventarioAlmacens { get; set; } = new List<InventarioAlmacen>();

    public virtual ICollection<InventarioRecepcionDetConciliacion> InventarioRecepcionDetConciliacions { get; set; } = new List<InventarioRecepcionDetConciliacion>();

    public virtual ICollection<InventarioRecepcionDet> InventarioRecepcionDets { get; set; } = new List<InventarioRecepcionDet>();

    public virtual LlantasMedida? LlantasMedida { get; set; }

    public virtual LlantasTipo? LlantasTipo { get; set; }

    public virtual ICollection<MttoExpressDetalleInsumo> MttoExpressDetalleInsumos { get; set; } = new List<MttoExpressDetalleInsumo>();

    public virtual ICollection<MttoExpressUnidadDetalleInsumo> MttoExpressUnidadDetalleInsumos { get; set; } = new List<MttoExpressUnidadDetalleInsumo>();

    public virtual ICollection<MttoInventarioBienesSerDInsumo> MttoInventarioBienesSerDInsumos { get; set; } = new List<MttoInventarioBienesSerDInsumo>();

    public virtual ICollection<MttoOrdenParte> MttoOrdenPartes { get; set; } = new List<MttoOrdenParte>();

    public virtual ICollection<MttoSolicitudDetLlanta> MttoSolicitudDetLlanta { get; set; } = new List<MttoSolicitudDetLlanta>();

    public virtual ICollection<MttoTareasInsumo> MttoTareasInsumos { get; set; } = new List<MttoTareasInsumo>();
}
