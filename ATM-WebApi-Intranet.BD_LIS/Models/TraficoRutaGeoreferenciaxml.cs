using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaGeoreferenciaxml
{
    public int IdRuta { get; set; }

    public int Consecutivo { get; set; }

    public string? Texto { get; set; }

    public decimal? Distancia { get; set; }

    public decimal? Tiempo { get; set; }

    public decimal? Longitud { get; set; }

    public decimal? Latitud { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
