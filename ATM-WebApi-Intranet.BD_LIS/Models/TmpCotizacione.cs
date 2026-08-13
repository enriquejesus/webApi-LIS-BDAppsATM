using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TmpCotizacione
{
    public int? Num { get; set; }

    public int? ProvNum { get; set; }

    public string? ProvNombre { get; set; }

    public decimal? Precio { get; set; }

    public decimal? Descuento { get; set; }

    public decimal? Preciofinal { get; set; }

    public DateTime? FecUltimaCompra { get; set; }

    public DateTime? Fecha { get; set; }

    public int? Orden { get; set; }

    public int? Localidad { get; set; }

    public int? ProvSel { get; set; }

    public int? LocSel { get; set; }

    public string? Observaciones { get; set; }
}
