using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGasoRutum
{
    public int IdUnico { get; set; }

    public int IdRuta { get; set; }

    public int IdGasProv { get; set; }

    public decimal? Litros { get; set; }

    public int Lleno { get; set; }

    public string IdIngreso { get; set; } = null!;

    public DateTime? FechaIngreso { get; set; }

    public virtual TraficoGasoProveedor IdGasProvNavigation { get; set; } = null!;

    public virtual SeguridadUsuario IdIngresoNavigation { get; set; } = null!;

    public virtual TraficoRutum IdRutaNavigation { get; set; } = null!;
}
