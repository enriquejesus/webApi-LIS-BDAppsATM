using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class RhoTipoSolicitud
{
    public int IdTipo { get; set; }

    public string DescSolicitud { get; set; } = null!;

    public string DesctoAdeudo { get; set; } = null!;

    public string? Pagoxbanco { get; set; }

    public int TimbrarSol { get; set; }

    public int AutoCalculoVaca { get; set; }

    public int Finiquito { get; set; }

    public virtual ICollection<RhoSolicitudPago> RhoSolicitudPagos { get; set; } = new List<RhoSolicitudPago>();
}
