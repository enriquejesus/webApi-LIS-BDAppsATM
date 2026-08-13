using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class MttoCicloServicio
{
    public string IdCiclo { get; set; } = null!;

    public string IdServicio { get; set; } = null!;

    public decimal? KmsHrs { get; set; }

    public string? TipoMedida { get; set; }

    public int? Secuencia { get; set; }

    public virtual MttoCiclo IdCicloNavigation { get; set; } = null!;

    public virtual MttoServicio IdServicioNavigation { get; set; } = null!;
}
