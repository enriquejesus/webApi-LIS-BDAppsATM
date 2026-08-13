using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcontableDefault
{
    public int IdRenglon { get; set; }

    public int IdActividad { get; set; }

    public int IdAccion { get; set; }

    public int IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public int IdAgrupador { get; set; }

    public string? StatusActividad { get; set; }

    public int? IdAccionUnica { get; set; }
}
