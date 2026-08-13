using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ContConfigcontable
{
    public int IdConfigcontable { get; set; }

    public int IdActividad { get; set; }

    public int IdAccion { get; set; }

    public int IdModulo { get; set; }

    public string? Descripcion { get; set; }

    public string? StatusDocumento { get; set; }

    public string? StatusActividad { get; set; }

    public string? ValorAccion { get; set; }

    public int IdConfigcuenta { get; set; }

    public int? IdAgrupador { get; set; }

    public int? IdAccionUnica { get; set; }

    public virtual ICollection<ContConfigcontabledet> ContConfigcontabledets { get; set; } = new List<ContConfigcontabledet>();

    public virtual ContConfigcuentum IdConfigcuentaNavigation { get; set; } = null!;
}
