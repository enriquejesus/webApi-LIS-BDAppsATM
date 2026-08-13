using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class CalendarioAnticiposded
{
    public int IdPeriodoSem { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaIni { get; set; }

    public DateTime? FechaFin { get; set; }
}
