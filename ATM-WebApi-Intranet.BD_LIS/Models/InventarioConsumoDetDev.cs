using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioConsumoDetDev
{
    public int IdArea { get; set; }

    public int IdAlmacen { get; set; }

    public int IdVale { get; set; }

    public string IdInsumo { get; set; } = null!;

    public int Renglon { get; set; }

    public string EstadoInsumo { get; set; } = null!;

    public string? IdActividad { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? Precio { get; set; }

    public int? Consignacion { get; set; }

    public string? NoEconomico { get; set; }

    public int? IdOrdenmtto { get; set; }

    public string? DescripcionInsumo { get; set; }

    public int? IdMultiEmpresa { get; set; }

    public virtual InventarioConsumoDev InventarioConsumoDev { get; set; } = null!;
}
