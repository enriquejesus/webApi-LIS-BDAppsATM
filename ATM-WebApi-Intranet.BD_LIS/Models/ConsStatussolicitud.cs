using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class ConsStatussolicitud
{
    public int IdStatussol { get; set; }

    public string StatusSolicitud { get; set; } = null!;

    public string DescStatussol { get; set; } = null!;

    public virtual ICollection<ConsSolicitud> ConsSolicituds { get; set; } = new List<ConsSolicitud>();
}
