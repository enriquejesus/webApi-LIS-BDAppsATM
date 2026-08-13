using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsStatusseguimiento
{
    public int IdStatusSeg { get; set; }

    public string StatusSeguimiento { get; set; } = null!;

    public string DescStatusseg { get; set; } = null!;

    public int MostrarACliente { get; set; }

    public string PosicionDefault { get; set; } = null!;

    public virtual ICollection<ConsSeguimientosolicitud> ConsSeguimientosolicituds { get; set; } = new List<ConsSeguimientosolicitud>();

    public virtual ICollection<ConsSolicitud> ConsSolicituds { get; set; } = new List<ConsSolicitud>();
}
