using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioDevoDet
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string EstadoInsumo { get; set; } = null!;

    public DateTime FechaCompra { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public decimal? PrecioCompra { get; set; }

    public decimal? PoRecepLine { get; set; }

    public string? NoEconomico { get; set; }

    public int Renglon { get; set; }

    public string? Descripcion { get; set; }

    public string? DescripcionInsumo { get; set; }

    public int? GrupoContable { get; set; }

    public int? RenglonRecepcion { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual InventarioDevo InventarioDevo { get; set; } = null!;
}
