using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSalidasDirD
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public string NoEconomico { get; set; } = null!;

    public string IdActividad { get; set; } = null!;

    public DateTime FechaCompra { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal? CantidadDevuelta { get; set; }

    public string? ChecarComponente { get; set; }

    public string? PoDescInsumo { get; set; }

    public string? VendorNum { get; set; }

    public decimal? CantidadSolicitada { get; set; }

    public decimal? IdValeRecep { get; set; }

    public int? GrupoContable { get; set; }

    public int? Renglon { get; set; }

    public int? IdDetalleOrden { get; set; }

    public string? InsumoReclamado { get; set; }

    public string? ObservacionesGarantia { get; set; }

    public int? Kms { get; set; }

    public int? IdProveedorGarantia { get; set; }

    public int? IdSeguimientoGarantia { get; set; }

    public int? DiasUltimoCambio { get; set; }

    public int? DiasUltimaCompra { get; set; }

    public int? KmsUltimoCambio { get; set; }

    public bool? PorDevolver { get; set; }

    public int? ExistenciaGarantia { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int StatusInsumoSal { get; set; }

    public int? GarantiaIdAreaOrden { get; set; }

    public int? GarantiaIdOrdenCompra { get; set; }

    public int? ValidaGarantiaInventarioMobile { get; set; }

    public string ObservacionesInsumo { get; set; } = null!;

    public int? IdKit { get; set; }

    public string InsumoMarcado { get; set; } = null!;

    public decimal? Preciofact { get; set; }

    public int? PorcentajeURefacciones { get; set; }

    public virtual InventarioAlmacenKitsInsumo? IdKitNavigation { get; set; }
}
