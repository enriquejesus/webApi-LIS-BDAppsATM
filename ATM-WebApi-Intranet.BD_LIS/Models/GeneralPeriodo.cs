using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class GeneralPeriodo
{
    public int IdPeriodo { get; set; }

    public int Anio { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string Descripcion { get; set; } = null!;
}
