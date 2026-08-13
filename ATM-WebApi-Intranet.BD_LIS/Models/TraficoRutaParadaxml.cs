using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRutaParadaxml
{
    public int IdRuta { get; set; }

    public int Consecutivo { get; set; }

    public string? Texto { get; set; }

    public decimal? TiempoParado { get; set; }

    public decimal? Carga { get; set; }

    public decimal? Descarga { get; set; }

    public string? Comentarios { get; set; }

    public decimal? Longitud { get; set; }

    public decimal? Latitud { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
