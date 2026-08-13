using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTransferD
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdTransferencia { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public string NoEconomico { get; set; } = null!;

    public DateTime FechaCompra { get; set; }

    public decimal? CantidadInsumo { get; set; }

    public decimal? Costo { get; set; }

    public decimal? CantidadRecibida { get; set; }

    public decimal? CantidadSolicitada { get; set; }

    public string? VendorNum { get; set; }

    public decimal? CantidadFacturacion { get; set; }

    public decimal? CantidadDevuelta { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? Renglon { get; set; }

    public virtual InventarioTransfer InventarioTransfer { get; set; } = null!;
}
