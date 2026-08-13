using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTarifaViaje
{
    public int IdTarifa { get; set; }

    public int? IdCliente { get; set; }

    public int? IdOrigen { get; set; }

    public int? IdDestino { get; set; }

    public int? IdProducto { get; set; }

    public decimal? TarifaKm { get; set; }

    public decimal? TarifaTon { get; set; }

    public decimal? TarifaViaje { get; set; }

    public decimal? CasetaCargado { get; set; }

    public decimal? CasetaVacio { get; set; }

    public decimal? TarifaTotal { get; set; }
}
