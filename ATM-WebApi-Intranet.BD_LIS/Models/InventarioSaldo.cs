using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class InventarioSaldo
{
    public decimal IdArea { get; set; }

    public decimal IdAlmacen { get; set; }

    public DateTime FechaRem { get; set; }

    public string IdInsumo { get; set; } = null!;

    public string? UnidadMedida { get; set; }

    public decimal? Cantidad { get; set; }

    public decimal? PrecioUnitario { get; set; }

    public decimal? CostoReal { get; set; }

    public decimal? CantOrdenada { get; set; }

    public decimal? IdRegistro { get; set; }

    public string? Afectado { get; set; }

    public decimal? PrecioInvAnterior { get; set; }

    public decimal? PrecioInvNuevo { get; set; }

    public decimal? PoNo { get; set; }

    public decimal? RemNo { get; set; }

    public DateTime? FechaAfectacion { get; set; }
}
