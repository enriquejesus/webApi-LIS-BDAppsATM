using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContabilidadPeriodo
{
    public int IdEjercicio { get; set; }

    public int IdPeriodo { get; set; }

    public string? Descripcion { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public int Status { get; set; }

    public virtual ContEjercicioContable IdEjercicioNavigation { get; set; } = null!;
}
