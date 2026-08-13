using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ManttoActividadContable
{
    public int IdActividad { get; set; }

    public int IdAccion { get; set; }

    public string? Descripcion { get; set; }

    public string? StatusDocumento { get; set; }

    public string? StatusActividad { get; set; }
}
