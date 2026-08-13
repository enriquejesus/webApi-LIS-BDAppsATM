using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioTransferdevd
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public int Consignacion { get; set; }

    public string NoEconomico { get; set; } = null!;

    public DateTime FechaCompra { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public int? Renglon { get; set; }

    public virtual InventarioTransferdev InventarioTransferdev { get; set; } = null!;
}
