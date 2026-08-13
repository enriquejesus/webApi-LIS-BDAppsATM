using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ReclamoIave
{
    public int Folio { get; set; }

    public DateTime? Fecha { get; set; }

    public string? Observaciones { get; set; }

    public string? IdIngreso { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public virtual SeguridadUsuario? IdIngresoNavigation { get; set; }
}
