using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContActividadContable
{
    public int IdActividad { get; set; }

    public int IdAccion { get; set; }

    public int IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public string? StatusDocumento { get; set; }

    public string? StatusActividad { get; set; }

    public string? ValorAccion { get; set; }

    public virtual ICollection<ContActividadContableDet> ContActividadContableDets { get; set; } = new List<ContActividadContableDet>();
}
