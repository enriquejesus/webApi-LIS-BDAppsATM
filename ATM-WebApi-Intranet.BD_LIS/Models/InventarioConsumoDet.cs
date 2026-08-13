using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsumoDet
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Renglon { get; set; }

    public decimal Cantidad { get; set; }

    public decimal Costo { get; set; }

    public string? DescripcionInsumo { get; set; }

    public decimal? CantidadFacturacion { get; set; }

    public decimal CantidadDevuelta { get; set; }

    public string? IdActividad { get; set; }

    public int? IdAreaDestino { get; set; }

    public int? IdAlmacenDestino { get; set; }

    public int? IdDeptoDestino { get; set; }

    public int GrupoContable { get; set; }

    public int? IdOrden { get; set; }

    public string? NumFactura { get; set; }

    public int? IdRecepfact { get; set; }

    public int? IdRecepfactdet { get; set; }

    public int? IdDetalleOrden { get; set; }

    public int? DiasUltimoCambio { get; set; }

    public int? DiasUltimaCompra { get; set; }

    public int? KmsUltimoCambio { get; set; }

    public int? IdProveedorGarantia { get; set; }

    public int? IdSeguimientoGarantia { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? IdMultiEmpresaDestino { get; set; }

    public decimal? Preciofact { get; set; }

    public int? IdCentrocostoUnidad { get; set; }

    public int? IdCentrocostoSucursal { get; set; }

    public int? IdCentrocostoTipoOperacion { get; set; }

    public int? IdCentrocostoLibre { get; set; }

    public int? IdCentrocostoPersonal { get; set; }

    public int? PorcentajeURefacciones { get; set; }

    public virtual InventarioConsumo InventarioConsumo { get; set; } = null!;
}
