using System;
using System.Collections.Generic;

namespace ATM_WebApi_Intranet.BD_LIS.Models;

public partial class TraficoGpocliente
{
    public int IdGpocliente { get; set; }

    public string DescGpocliente { get; set; } = null!;

    public string Status { get; set; } = null!;

    public string IdIngreso { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }

    public virtual ICollection<TraficoCliente> TraficoClientes { get; set; } = new List<TraficoCliente>();
}
