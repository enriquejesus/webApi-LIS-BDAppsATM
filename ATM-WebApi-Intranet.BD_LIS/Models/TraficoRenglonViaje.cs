using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoRenglonViaje
{
    public int IdArea { get; set; }

    public int NoViaje { get; set; }

    public int NoGuia { get; set; }

    public int IdTramo { get; set; }

    public decimal ConsecutivoViaje { get; set; }

    public string? StatusKm { get; set; }

    public int DireccionTramo { get; set; }

    public int Ramal { get; set; }

    public string DescTramo { get; set; } = null!;

    public int KmsTramo { get; set; }

    public decimal? VolRecuperado { get; set; }

    public int? IdAreaGuia { get; set; }

    public virtual TraficoTramo IdTramoNavigation { get; set; } = null!;

    public virtual TraficoViaje TraficoViaje { get; set; } = null!;
}
