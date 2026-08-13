using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoTramoxml
{
    public int IdTramo { get; set; }

    public int IdRuta { get; set; }

    public int Consecutivo { get; set; }

    public string? NombreTramo { get; set; }

    public decimal? KmsTramo { get; set; }

    public string? InicioTramo { get; set; }

    public string? FinTramo { get; set; }

    public string? ClaseTramo { get; set; }

    public string? Rpd { get; set; }

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
