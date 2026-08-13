using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class PersonalPersonalAdicionale
{
    public int IdPersonal { get; set; }

    public string? Calificacion { get; set; }

    public string? Residencia { get; set; }

    public DateTime? FechaVencRc { get; set; }

    public DateTime? FechaUltCasa { get; set; }

    public string? Observaciones { get; set; }

    public decimal? SalarioBaseCotizacion { get; set; }
}
