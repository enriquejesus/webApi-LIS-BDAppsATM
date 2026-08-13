using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcontableAccion
{
    public int IdActividad { get; set; }

    public int IdAccionUnica { get; set; }

    public string Descripcion { get; set; } = null!;
}
